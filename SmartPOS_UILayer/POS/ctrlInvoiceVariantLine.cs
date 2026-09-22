using Microsoft.Extensions.DependencyInjection;
using SmartPOS_UILayer.Preferences;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer.POS
{
    public partial class ctrlInvoiceVariantLine : UserControl
    {
        public event EventHandler OnInvoiceVariantQuantityChanged;
        public event EventHandler OnInvoiceVariantRemoved;
        private int _productVariantId;
        private readonly IServiceProvider _serviceProvider;
        private readonly IPreferencesManager Preferences;
        public ctrlInvoiceVariantLine()
        {
            InitializeComponent();
            _serviceProvider = Program.ServiceProvider;
            if (_serviceProvider == null)
                return;
            Preferences = _serviceProvider.GetRequiredService<IPreferencesManager>();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Preferences.ApplyAllFromCurrent(this);
            pnlLine.FillColor = ControlPaint.Light(pnlLine.FillColor, 0.15F);
            pnlLine.BackColor = pnlLine.FillColor;
            nudQuantity.Minimum = 1;
            lblUnitPrice.BackColor = pnlLine.FillColor;
            lblProductName.BackColor = pnlLine.FillColor;
            lblProductVariantName.BackColor = pnlLine.FillColor;
            lblTotalPrice.BackColor = pnlLine.FillColor;
            nudQuantity.ForeColor = Preferences.Theme.Current.SuccessColor;
            nudQuantity.BackColor = pnlLine.FillColor;
            this.Margin = new Padding(5);
        }

        private void nudQuantity_ValueChanged(object sender, EventArgs e)
        {
            lblTotalPrice.Text = (decimal.Parse(lblUnitPrice.Text) * nudQuantity.Value).ToString("F2");
            OnInvoiceVariantQuantityChanged?.Invoke(this,EventArgs.Empty); 
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            OnInvoiceVariantRemoved?.Invoke(this,EventArgs.Empty);
        }

        public required int ProductVariantId
        {
            get => _productVariantId;
            set => _productVariantId = value;
        }

        public string ProductVariantName
        {
            get => lblProductVariantName.Text;
            set => lblProductVariantName.Text = value;
        }

        public string ProductName
        {
            get => lblProductName.Text;
            set => lblProductName.Text = value;
        }

        public decimal UnitPrice
        {
            get => decimal.Parse(lblUnitPrice.Text);
            set => lblUnitPrice.Text = value.ToString();
        }

        public decimal TotalPrice
        {
            get => decimal.Parse(lblTotalPrice.Text);
        }

        public decimal ProductVariantQuantity
        {
            get => nudQuantity.Value;
            set => nudQuantity.Value = value;
        }

        public decimal ProductVariantMaxQuantity
        {
            get => nudQuantity.Maximum;
            set => nudQuantity.Maximum = value;
        }
    }
}
