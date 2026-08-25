using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using RepositoryLayer.Repositories.CashSessions.Enums;
using ServiceLayer.CashSessions;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace SmartPOS_UILayer.CashSessions
{
    public partial class frmTransferCashSession : frmBase
    {
        public event EventHandler OnTransfered; 
        private readonly ICashSessionService _cashSessionService;
        public frmTransferCashSession()
        {
            InitializeComponent();
            if (ServiceProvider == null)
                return; 

            _cashSessionService = ServiceProvider
                .GetRequiredService<ICashSessionService>();
        }

        protected override void SetLanguageKeys()
        {
            lblCurrentCashierTitle.Tag = LanguageKeys.CurrentCashier;
            lblNewCashierTitle.Tag = LanguageKeys.NewCashier;
            btnClose.Tag = LanguageKeys.Close;
            btnTransfer.Tag = LanguageKeys.Transfer;
            lblTitle.Tag = LanguageKeys.TransferCashSessionTitle;
        }

        protected override async void OnLoad(EventArgs e)
        { 
            var details = await _cashSessionService
                .GetTransferCashSessionDetailsAsync();
            if (details == null)
            {
                this.Close();
                return;
            }

            lblCurrentCashierValue.Text = details.CashierFullName;
            FillCashiersInComboBox(details);
            SetLanguageKeys();
            base.OnLoad(e);
        }

        private void FillCashiersInComboBox(GetTransferCashSessionDetailsResponse details)
        {
            cbCashiers.DisplayMember = "Text";
            cbCashiers.ValueMember = "Value";

            cbCashiers.DataSource = details.Cashiers
                .Where(c=>c.FullName!=details.CashierFullName)
                .Select(c => new
                {
                    Text = c.FullName,
                    Value = (object)c.CashierId
                }) 
                .Prepend(new // first element
                {
                    Text = LanguageApplier.Get(LanguageKeys.SelectCashier),
                    Value = (object)null
                })
                .ToList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnTransfer_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
               LanguageApplier.Get(LanguageKeys.TransferCashSessionText),
               LanguageApplier.Get(LanguageKeys.TransferCashSessionCaption),
               MessageBoxButtons.OKCancel,
               MessageBoxIcon.Question) == DialogResult.Cancel)
                return;
             
            var status = await _cashSessionService
               .TransferCashSessionCashierAsync(Convert.ToInt32(cbCashiers.SelectedValue));
            OnTransfered?.Invoke(this,EventArgs.Empty);
            switch (status)
            {
                case enTransferCashSessionStatus.Succeeded:

                    {
                        if (MessageBox.Show(
                         LanguageApplier.Get(LanguageKeys.TransferCashSessionSuccessText),
                         LanguageApplier.Get(LanguageKeys.TransferCashSessionSuccessCaption),
                         MessageBoxButtons.OK,
                         MessageBoxIcon.Information) == DialogResult.OK)
                            this.Close();
                        break;
                    }

                case enTransferCashSessionStatus.OpenSessionNotFound:

                    {
                        MessageBox.Show(
                          LanguageApplier.Get(LanguageKeys.OpenSessionNotFoundText),
                          LanguageApplier.Get(LanguageKeys.OpenSessionNotFoundCaption),
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Warning); 
                        break;
                    }

                case enTransferCashSessionStatus.CashierIdNotChanged:

                    {
                        MessageBox.Show(
                         LanguageApplier.Get(LanguageKeys.CashierIdNotChangedText),
                         LanguageApplier.Get(LanguageKeys.CashierIdNotChangedCaption),
                         MessageBoxButtons.OK,
                         MessageBoxIcon.Warning); 
                        break;
                    }

                default:
                    {
                        MessageBox.Show(
                            LanguageApplier.Get(LanguageKeys.TransferCashSessionFailedText),
                            LanguageApplier.Get(LanguageKeys.TransferCashSessionTitle),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error); 
                        break;
                    }
            }
        }
    }
}
