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
using System.Windows.Forms;

namespace SmartPOS_UILayer.CashSessions
{
    public partial class navCashSession : ctrlBaseDashboard
    {
        private readonly ICashSessionService _cashSessionService;
        public navCashSession()
        {
            InitializeComponent();
            _cashSessionService = ServiceProvider
                .GetRequiredService<ICashSessionService>();
        }

        protected override async void OnLoad(EventArgs e)
        { 
            base.OnLoad(e);
            SetLanguageKeys();
            Preferences.ApplyLanguageFromCurrent(this);
            var cashSession = await _cashSessionService.GetCurrentCashSessionAsync(); 
            if(cashSession is null)
            {
                SetClosedCashSessionProberties();
                return; 
            }
            SetCashSessionValues(cashSession); 
        }

        private void SetClosedCashSessionProberties()
        {
            string emptyValue = "N/A";
            lblCashierValue.Text = emptyValue;
            lblDurationValue.Text = emptyValue;
            lblInvoicesValue.Text = emptyValue;
            lblOpeningCashValue.Text = emptyValue;
            lblReturnsValue.Text = emptyValue;
            lblSalesValue.Text = emptyValue;
            lblSessionStartedAtValue.Text = emptyValue;
            lblStatusValue.Text = enCashSessionStatus.Closed.ToString();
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
            lblStatusValue.Text= cashSession.Status == enCashSessionStatus.Open? 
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

        private void btnForceClose_Click(object sender, EventArgs e)
        {

        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            frmTransferCashSession frm=new frmTransferCashSession();
            frm.ShowDialog();
        }
    }
}
