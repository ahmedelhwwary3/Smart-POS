using FluentValidation.Resources;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using RepositoryLayer.Repositories.CashSessions.Enums;
using ServiceLayer.CashSessions;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryLayer.Repositories.Users.Enums;
using System.Windows.Forms;

namespace SmartPOS_UILayer.CashSessions
{
    public partial class navCashSession : ctrlBaseDashboard
    {
        // EVENT ON FORCE CLOSE || ONTRANSFER (REFRESH LAUNCHER) , ALSO: Other Events
        public event EventHandler OnForceClose;

        private readonly ICashSessionService _cashSessionService;
        public navCashSession()
        {
            InitializeComponent();
            _cashSessionService = ServiceProvider
                .GetRequiredService<ICashSessionService>();
        }

        protected override async void OnLoad(EventArgs e)
        { 
            Preferences.ApplyLanguageFromCurrent(this);
            btnForceClose.Enabled = Session.User.HasPermission(enPermissions.CloseCashSession);
            btnTransfer.Enabled = Session.User.HasPermission(enPermissions.TransferCashSession);
            var cashSession = await _cashSessionService.GetCurrentCashSessionAsync();
            if (cashSession is null || cashSession.Status != enCashSessionStatus.Open)
                SetClosedCashSessionProberties();
            else
                SetCashSessionValues(cashSession);
            SetLanguageKeys();
            base.OnLoad(e);
        }

        private void SetClosedCashSessionProberties()
        {
            string emptyValue = "N/A";
            btnForceClose.Enabled = false;
            btnTransfer.Enabled = false;

            lblCashierValue.Text = emptyValue;
            lblDurationValue.Text = emptyValue;
            lblInvoicesValue.Text = emptyValue;
            lblOpeningCashValue.Text = emptyValue;
            lblReturnsValue.Text = emptyValue;
            lblSalesValue.Text = emptyValue;
            lblSessionStartedAtValue.Text = emptyValue;
            lblStatusValue.Tag=LanguageKeys.Closed;
        }

        private void SetCashSessionValues(GetCurrentCashSessionResponse cashSession)
        {
            lblCashierValue.Text = cashSession.CashierName;
            lblDurationValue.Text = cashSession.Duration.ToString(GlobalFormats.CashSessionDuration);
            lblInvoicesValue.Text = cashSession.InvoicesCount.ToString();
            lblOpeningCashValue.Text = cashSession.OpeningCash.ToString("F2");
            lblReturnsValue.Text = cashSession.TotalReturns.ToString("F2");
            lblSalesValue.Text = cashSession.TotalSales.ToString("F2");
            lblSessionStartedAtValue.Text = cashSession.OpenedAt.ToString();
            lblStatusValue.Text = cashSession.Status == enCashSessionStatus.Open ?
                LanguageApplier.Get(LanguageKeys.Open) :
                LanguageApplier.Get(LanguageKeys.Closed);
        }

        protected override void SetLanguageKeys()
        {
            this.SubitleTag = LanguageKeys.CashSessionDescription;
            this.TitleTag = LanguageKeys.CashSession;
            lblActionsTitle.Tag = LanguageKeys.Actions;
            lblCashierTitle.Tag = LanguageKeys.Cashier;
            lblDurationTitle.Tag = LanguageKeys.Duration;
            lblInvoicesTitle.Tag = LanguageKeys.Invoices;
            lblOpeningCashTitle.Tag = LanguageKeys.OpeningCash;
            lblReturnsTitle.Tag = LanguageKeys.Returns;
            lblSalesTitle.Tag = LanguageKeys.Sales;
            lblSessionStartedAtTitle.Tag = LanguageKeys.SessionStartedAt;
            lblStatusTitle.Tag = LanguageKeys.Status;
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            frmTransferCashSession frm = new frmTransferCashSession();
            frm.ShowDialog();
        }

        private async void btnForceClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                LanguageApplier.Get(LanguageKeys.ForceCloseCashSessionText),
                LanguageApplier.Get(LanguageKeys.ForceCloseCashSessionTitle),
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question) == DialogResult.OK)
            {
                var status = await _cashSessionService.ForceCloseCashSessionAsync();
                switch (status)
                {
                    case enForceCloseCashSessionStatus.OpenSessionNotFound:
                        {
                            MessageBox.Show(
                                LanguageApplier.Get(LanguageKeys.OpenSessionNotFoundText),
                                LanguageApplier.Get(LanguageKeys.OpenSessionNotFoundTitle),
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                            break;
                        }
                    default: // Succeeded
                        {
                            if (MessageBox.Show(
                                  LanguageApplier.Get(LanguageKeys.ForceCloseCashSessionSuccessText),
                                  LanguageApplier.Get(LanguageKeys.ForceCloseCashSessionSuccessTitle),
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information) == DialogResult.OK)
                            {
                                OnForceClose?.Invoke(this,EventArgs.Empty);// Alert Only (EMPTY)
                                btnForceClose.Enabled = false;
                                btnTransfer.Enabled = false;
                            }
                            break;
                        }
                }
            }
        }
    }
}
