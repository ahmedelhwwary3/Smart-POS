using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Suite;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Repositories.Invoices.DTOs;
using RepositoryLayer.Repositories.Invoices.Enums;
using RepositoryLayer.Repositories.UserPreferences.Enums;
using RepositoryLayer.Repositories.Users.Enums;
using ServiceLayer.Invoices;
using SmartPOS_UILayer.CashSessions;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Controls;
using SmartPOS_UILayer.Global.Helpers; 
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Preference.Theme;
using SmartPOS_UILayer.Products;
using SmartPOS_UILayer.Resources;
using SmartPOS_UILayer.SecurityAlerts; 
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer.Dashboard
{
    public partial class navDashboard : navBaseDashboard
    { 
        private IInvoiceService _invoiceService;

        public navDashboard()
        {
            InitializeComponent();

            if (ServiceProvider == null)
                return;

            _invoiceService = ServiceProvider
             .GetRequiredService<IInvoiceService>();
        }

        protected override async void OnLoad(EventArgs e)
        {
            if (ServiceProvider == null)
                return;

            SetLanguageKeys(); 
            if (Session.Cash == null)
            {
                base.OnLoad(e);
                this.Enabled=false;
                return;
            }

            var dashboard = await _invoiceService
                .GetDashboardAsync(Session.Cash.SessionId);

            dashboard.SystemAlerts.LicenseRemainingDays =
            LicenseHelper.GetRemainingDays(); 
            this.TitleTag = LanguageKeys.DashboardStatistics;
            this.SubitleTag = LanguageKeys.SystemOverview;
            this.BackColor = Preferences.Theme.Current.WindowBackground;
            Preferences.ApplyAllFromCurrent(this);
            base.OnLoad(e);
            SetCashSessionValues(dashboard.CashSession);
            SetUserControlProberties(dashboard.Statistics); 
            SetSystemAlertsValues(dashboard); 
            
        }

        
        private void SetCashSessionValues(DashboardCashSession session)
        {
            lblCashierValue.Text = session.CashierName.ToString();
            lblDurationValue.Text = session.Duration.ToString();
            lblSessionStartedAtValue.Text = session.OpenedAt.ToString();
            lblOpeningCashValue.Text = session.OpeningCash.ToString();
        }
        private void SetSystemAlertsValues(GetDashboardResponse dashboard)
        {
            lblLicenseRemainingDaysValue.Text = dashboard.SystemAlerts.LicenseRemainingDays.ToString();
            lblLowStockProductsValue.Text = dashboard.SystemAlerts.LowStockProducts.ToString();
            lblInventoryDifferencesValue.Text = dashboard.SystemAlerts.InventoryDifferences.ToString();
            lblFailedLoginAttemptsValue.Text = dashboard.SystemAlerts.FailedLoginAttempts.ToString();
        }

        protected override void SetLanguageKeys()
        {
            lblCashSessionHeader.Tag = LanguageKeys.CashSession;
            lblCashierTitle.Tag = LanguageKeys.Cashier;
            lblOpeningCashTitle.Tag = LanguageKeys.OpeningCash;
            lblSessionStartedAtTitle.Tag = LanguageKeys.SessionStartedAt;
            lblDurationTitle.Tag = LanguageKeys.Duration;

            lblSystemAlertsHeader.Tag = LanguageKeys.SystemAlerts;
            lblLowStockProductsTitle.Tag = LanguageKeys.LowStockProducts;
            lblFailedLoginAttemptsTitle.Tag = LanguageKeys.FailedLoginAttempts;
            lblLicenseRemainingDaysTitle.Tag = LanguageKeys.LicenseRemainingDays;
            lblInventoryDifferenceTitle.Tag = LanguageKeys.InventoryDifference;

            lblSystemWarningsHeader.Tag = LanguageKeys.SystemWarnings;  
            lblFailedLoginAttemptsTitle.Tag = LanguageKeys.FailedLoginAttempts; 
            lblInventoryDifferenceTitle.Tag = LanguageKeys.InventoryDifference;

            ctrlCustomers.TitleTag = LanguageKeys.Customers;
            ctrlProfits.TitleTag = LanguageKeys.Profits;
            ctrlReturns.TitleTag = LanguageKeys.Returns;
            ctrlSales.TitleTag = LanguageKeys.Sales;
            ctrlInvoices.TitleTag = LanguageKeys.Invoices;

            lblCashierValue.Tag= LanguageKeys.NotAvailable;
            lblDurationValue.Tag= LanguageKeys.NotAvailable;
            lblFailedLoginAttemptsValue.Tag= LanguageKeys.NotAvailable;
            lblLicenseRemainingDaysValue.Tag= LanguageKeys.NotAvailable;
            lblLowStockProductsValue.Tag= LanguageKeys.NotAvailable;
            lblOpeningCashValue.Tag= LanguageKeys.NotAvailable;
            lblSessionStartedAtValue.Tag= LanguageKeys.NotAvailable;
            ctrlCustomers.ValueTag= LanguageKeys.NotAvailable;
            ctrlInvoices.ValueTag = LanguageKeys.NotAvailable;
            ctrlProfits.ValueTag = LanguageKeys.NotAvailable;
            ctrlSales.ValueTag = LanguageKeys.NotAvailable;
            ctrlReturns.ValueTag = LanguageKeys.NotAvailable;
        }
        private void SetUserControlProberties(DashboardSessionStatistics statistics)
        {
            SetCardValues(statistics);
            pnlSystemAlertsCard.BackColor = pnlCashSessionCard.FillColor;   
            pnlCashSessionCard.BackColor = pnlCashSessionCard.FillColor; 
        }

        private void SetCardValues(DashboardSessionStatistics statistics)
        {
            ctrlReturns.Enabled = Session.User
                .HasPermission(enPermissions.ViewProfits);
            if (ctrlReturns.Enabled)
            {
                ctrlReturns.ChangePercentage = statistics.ReturnsChangePercentage;
                ctrlReturns.ValueText = (statistics.TotalReturns).ToString("F2");
                ctrlReturns.Icon = Icons.returns64;
            }

            ctrlProfits.Enabled = Session.User
                .HasPermission(enPermissions.ViewProfits);
            if (ctrlProfits.Enabled)
            {
                ctrlProfits.ChangePercentage = statistics.ProfitsChangePercentage;
                ctrlProfits.ValueText = (statistics.TotalProfits).ToString("F2");
                ctrlProfits.Icon = Icons.profits;
            }

            ctrlSales.ChangePercentage = statistics.SalesChangePercentage;
            ctrlSales.ValueText = (statistics.TotalSales).ToString("F2");
            ctrlSales.Icon = Icons.sales64;

            ctrlInvoices.ChangePercentage = statistics.InvoicesChangePercentage;
            ctrlInvoices.ValueText = (statistics.InvoicesCount).ToString();
            ctrlInvoices.Icon = Icons.invoice_64;

            ctrlCustomers.ChangePercentage = statistics.CustomersChangePercentage;
            ctrlCustomers.ValueText = (statistics.CustomersCount).ToString();
            ctrlCustomers.Icon = Icons.customer64;
        }

        private void btnLowStockProducts_Click(object sender, EventArgs e)
        {
            frmLicenseExpiring frm = new frmLicenseExpiring();
            frm.ShowDialog();
        }

        private void btnFailedLoginAttempts_Click(object sender, EventArgs e)
        {
            frmLicenseExpiring frm = new frmLicenseExpiring();
            frm.ShowDialog();
        }

        private void btnLicenseRemainingDays_Click(object sender, EventArgs e)
        {
            frmLicenseExpiring frm = new frmLicenseExpiring();
            frm.ShowDialog();
        }

        private void btnInventoryDifference_Click(object sender, EventArgs e)
        {
            frmLicenseExpiring frm = new frmLicenseExpiring();
            frm.ShowDialog();
        }

        private void btnCashier_Click(object sender, EventArgs e)
        {
            frmCashSessionReview frm= new frmCashSessionReview();
            frm.ShowDialog();
        }
    }
}
