 
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Repositories.Invoices.DTOs;
using RepositoryLayer.Repositories.SuspendedInvoices.DTOs;
using ServiceLayer.SuspendedInvoices;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Forms;

namespace SmartPOS_UILayer.POS
{
    public partial class dlgSuspendedInvoices : dlgBase
    {
        public class OnSuspendedInvoiceSelectedEventArgs : EventArgs
        {
            public GetSessionInvoiceResponse SelectedInvoice { get; set; }
            public OnSuspendedInvoiceSelectedEventArgs(GetSessionInvoiceResponse selectedInvoice)
            {
                this.SelectedInvoice = selectedInvoice;
            }
        }

        private int _suspendedInvoiceId; 
        public event EventHandler<OnSuspendedInvoiceSelectedEventArgs> OnSuspendedInvoiceSelectedForComplete;
        private readonly ISuspendedInvoiceService _suspendedInvoiceService;
        private bool _IsLoading = true;
        protected ToolStripMenuItem cmsCompleteInvoiceItem1;
        public dlgSuspendedInvoices()
        {
            InitializeComponent();
            _suspendedInvoiceService = ServiceProvider.GetRequiredService<ISuspendedInvoiceService>();
        }

        protected override async void OnLoad(EventArgs e)
        {
            cmsCompleteInvoiceItem1 = new ToolStripMenuItem()
            {
                Name = "cmsCompleteInvoiceItem1",
            };
            cmsCompleteInvoice.Items.Clear();
            cmsCompleteInvoice.Items.Add(cmsCompleteInvoiceItem1);
            SetLanguageKeys();
            base.OnLoad(e);
            lblTotalPriceValue.ForeColor = Preferences.Theme.Current.SuccessColor;
            lblTotalPriceText.ForeColor = Preferences.Theme.Current.SuccessColor;
            var suspendedInvoices = await _suspendedInvoiceService
                .GetAllCashSessionSuspendedInvoicesAsync(Session.Cash.SessionId);
            dgvSuspendedInvoices.DataSource = suspendedInvoices;
            dgvSuspendedInvoices.Columns[nameof(GetAllCashSessionSuspendedInvoicesResponse.SuspendedInvoiceId)].Visible = false;
            dgvSuspendedInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;  
            cmsCompleteInvoiceItem1.Click += CompleteInvoice;
            _IsLoading = false;
        }

        protected override void SetLanguageKeys()
        {
            this.Tag = LanguageKeys.SuspendendInvoices;
            lblSuspendedAtText.Tag = LanguageKeys.SuspendedAt;
            lblSuspendedInvoices.Tag = LanguageKeys.SuspendendInvoices;
            lblTotalPriceText.Tag = LanguageKeys.TotalPrice;
            lblDeliverylFeeText.Tag = LanguageKeys.DeliveryFee;
            lblDiscountText.Tag = LanguageKeys.DiscountAmount;
            lblInvoiceDetails.Tag = LanguageKeys.InvoiceDetails;
            lblSubTotalText.Tag = LanguageKeys.SubTotal;
            cmsCompleteInvoiceItem1.Text = LanguageApplier.Get(LanguageKeys.CompleteInvoice);
        }

        private async void CompleteInvoice(object sender, EventArgs e)
        { 
            var invoice = await _suspendedInvoiceService.CompleteSuspendedInvoiceBySuspendedIdAsync(_suspendedInvoiceId);
            if(invoice==null)
            {
                MessageBox.Show(
                    LanguageApplier.Get(LanguageKeys.SuspendendInvoiceNotFoundText), 
                    LanguageApplier.Get(LanguageKeys.SuspendendInvoiceNotFoundCaption),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            OnSuspendedInvoiceSelectedForComplete?.Invoke(this, new OnSuspendedInvoiceSelectedEventArgs(invoice));
            this.Close();
        }

        private void dgvSuspendedInvoices_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvSuspendedInvoices.Columns.Count != 4)
                throw new Exception();


            dgvSuspendedInvoices.Columns[nameof(GetAllCashSessionSuspendedInvoicesResponse.CustomerName)].HeaderText =
                LanguageApplier.Get(LanguageKeys.CustomerName);

            dgvSuspendedInvoices.Columns[nameof(GetAllCashSessionSuspendedInvoicesResponse.TotalPrice)].HeaderText =
                LanguageApplier.Get(LanguageKeys.TotalPrice);

            dgvSuspendedInvoices.Columns[nameof(GetAllCashSessionSuspendedInvoicesResponse.ItemCount)].HeaderText =
                LanguageApplier.Get(LanguageKeys.ItemCount);

            dgvSuspendedInvoices.Columns[
            nameof(GetAllCashSessionSuspendedInvoicesResponse.CustomerName)].FillWeight = 50;

            dgvSuspendedInvoices.Columns[
                nameof(GetAllCashSessionSuspendedInvoicesResponse.ItemCount)].FillWeight = 20;

            dgvSuspendedInvoices.Columns[
                nameof(GetAllCashSessionSuspendedInvoicesResponse.TotalPrice)].FillWeight = 30;

        }
         
        private void DisplaySuspendedInvoiceDetails(GetCashSessionSuspendedInvoiceResponse suspendedInvoice)
        {
            flwItems.Controls.Clear();
            lblCustomerValue.Text = suspendedInvoice.CustomerName;
            lblDeliverylFeeValue.Text = suspendedInvoice?.DeliveryFee?.ToString("F2");
            lblDiscountValue.Text = suspendedInvoice?.Discount?.ToString("F2");
            lblSubTotalValue.Text = suspendedInvoice?.SubTotal.ToString("F2");
            lblTotalPriceValue.Text = suspendedInvoice?.TotalPrice.ToString("F2");
            lblSuspendedAtValue.Text = suspendedInvoice?.SuspendedAt.ToString(GlobalFormats.DashboardDateTime);
            foreach (var variant in suspendedInvoice.Items)
            {
                var item = new ctrlSuspendedInvoiceItem
                {
                    ProductVariantName = variant.VariantName,
                    ProductName = variant.ProductName,
                    UnitPrice = variant.UnitPrice,
                    Quantity = variant.Quantity,
                    TotalPrice = variant.UnitPrice * variant.Quantity
                };
                flwItems.Controls.Add(item);
            }
        }

        private async void dgvSuspendedInvoices_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSuspendedInvoices.CurrentRow == null || _IsLoading)
                return;

            var row = dgvSuspendedInvoices.CurrentRow;
            _suspendedInvoiceId = (int)row.Cells[nameof
                (GetAllCashSessionSuspendedInvoicesResponse.SuspendedInvoiceId)].Value;
            var suspendedInvoice = await _suspendedInvoiceService
                .GetCashSessionSuspendedInvoiceAsync(_suspendedInvoiceId);
            DisplaySuspendedInvoiceDetails(suspendedInvoice);
        }
    }
}
