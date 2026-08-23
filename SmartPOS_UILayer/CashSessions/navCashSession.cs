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
    public partial class navCashSession : navBaseDashboard
    { 
        public event EventHandler OnForceClose;
        public event EventHandler OnTransfered; 
        private readonly ICashSessionService _cashSessionService;
        public navCashSession()
        {
            InitializeComponent();
            _cashSessionService = ServiceProvider
                .GetRequiredService<ICashSessionService>();
        }

        protected override async void OnLoad(EventArgs e)
        {  
            SetLanguageKeys();
            var cashSession = await _cashSessionService.GetCurrentCashSessionAsync();
            bool hasOpenSession = cashSession is not null && cashSession.Status == enCashSessionStatus.Open;
            btnForceClose.Enabled = hasOpenSession && Session.User.HasPermission(enPermissions.CloseCashSession);
            btnTransfer.Enabled = hasOpenSession && Session.User.HasPermission(enPermissions.TransferCashSession); 
            if (hasOpenSession)
                SetOpenCashSessionValues(cashSession);
            else
                SetClosedCashSessionProberties();
            base.OnLoad(e);
            Preferences.ApplyLanguageFromCurrent(this);
            
        }

        private void SetClosedCashSessionProberties()
        { 
            pnlActions.Enabled = false;
            pnlCashSessionDetails.Enabled = false;

            lblStatusValue.Tag = LanguageKeys.Closed;  
            lblCashierValue.Tag = LanguageKeys.NotAvailable;
            lblDurationValue.Text = LanguageKeys.NotAvailable;
            lblInvoicesValue.Text = LanguageKeys.NotAvailable;
            lblOpeningCashValue.Text = LanguageKeys.NotAvailable;
            lblReturnsValue.Text = LanguageKeys.NotAvailable;
            lblSalesValue.Text = LanguageKeys.NotAvailable;
            lblSessionStartedAtValue.Text = LanguageKeys.NotAvailable; 
        }

        private void SetOpenCashSessionValues(GetCurrentCashSessionResponse cashSession)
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

            btnForceClose.Tag=LanguageKeys.ForceClose;
            btnTransfer.Tag=LanguageKeys.Transfer;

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
            //MessageBox.Show("Are you sure"); && debug TRANSFER navDASHBOARD.ENABLED
            frmTransferCashSession frm = new frmTransferCashSession();
            frm.OnTransfered += OnTransfered;
            frm.OnTransfered += RefreshFormData;
            frm.ShowDialog();
        }

        private async void RefreshFormData(object sender, EventArgs e)
        { 
            Session.Cash = await _cashSessionService
                .GetLoginCashSessionByUserIdAsync(Session.User.Id);
            OnLoad(null);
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
                                Session.Cash = null;
                                OnForceClose?.Invoke(this,EventArgs.Empty);  
                                SetClosedCashSessionProberties(); 
                            }
                            break;
                        }
                }
            }
        }
    }
}
