using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Suite;
using Microsoft.Extensions.DependencyInjection;
using ServiceLayer.Invoices;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Preference.Theme;
using SmartPOS_UILayer.Resources;
using SmartPOS_UILayer.SecurityAlerts;
using RepositoryLayer.Repositories.Invoices.Enums;
using RepositoryLayer.Repositories.UserPreferences.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using RepositoryLayer.Repositories.Users.Enums;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SmartPOS_UILayer.Global;
using System.Diagnostics;
using RepositoryLayer.Repositories.Invoices.DTOs;
using SmartPOS_UILayer.Products;
using SmartPOS_UILayer.SystemManagement.CardControls;
using SmartPOS_UILayer.Global.Helpers;
using System.Security.AccessControl;
using SmartPOS_UILayer.Shift;

namespace SmartPOS_UILayer.SystemMangement
{
    public partial class ctrlDashboard : BaseDashboardUserControl
    {
        private IInvoiceService _invoiceService;

        public ctrlDashboard()
        {
            InitializeComponent();

            if (ServiceProvider == null)
                return;

            _invoiceService = ServiceProvider
             .GetRequiredService<IInvoiceService>();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            var dashboard = await _invoiceService
                .GetDashboardAsync(Session.Cash.SessionId);
            dashboard.SystemAlerts.LicenseRemainingDays =
                LicenseHelper.GetRemainingDays();

            this.TitleTag = "DashboardStatistics";
            this.SubitleTag = "SystemOverview";
            this.BackColor = Preferences.Theme.Current.WindowBackground;
             
            SetUserControlProberties(dashboard.Statistics);
            Preferences.ApplyLanguageFromCurrent(this);

            SetCashSessionValues(dashboard.CashSession);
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

            ctrlCustomers.TitleTag = LanguageKeys.Customers;
            ctrlProfits.TitleTag = LanguageKeys.Profits;
            ctrlReturns.TitleTag = LanguageKeys.Returns;
            ctrlSales.TitleTag = LanguageKeys.Sales;
            ctrlInvoices.TitleTag = LanguageKeys.Invoices;
        }
        private void SetUserControlProberties(DashboardSessionStatistics statistics)
        {
            SetLanguageKeys();
            ctrlProfits.Enabled = Session.User
                .HasPermission(enPermissions.ViewProfits);
            ctrlProfits.ChangePercentage = Session.User
                .HasPermission(enPermissions.ViewProfits)? statistics.ReturnsChangePercentage: 0;
            ctrlProfits.Value = Session.User
                .HasPermission(enPermissions.ViewProfits) ? (statistics.Profits).ToString("F2") : "N/A";
            ctrlProfits.Icon = Icons.profits;
      
            ctrlReturns.ChangePercentage = statistics.ReturnsChangePercentage;
            ctrlReturns.Value = (statistics.Returns).ToString("F2");
            ctrlReturns.Icon = Icons.returns64;
          
            ctrlSales.ChangePercentage = statistics.SalesChangePercentage;
            ctrlSales.Value = (statistics.Sales).ToString("F2");
            ctrlSales.Icon = Icons.sales64;
          
            ctrlInvoices.ChangePercentage = statistics.InvoicesChangePercentage;
            ctrlInvoices.Value = (statistics.Invoices).ToString();
            ctrlInvoices.Icon = Icons.invoice_64;
             
            ctrlCustomers.ChangePercentage = statistics.CustomersChangePercentage;
            ctrlCustomers.Value = (statistics.Customers).ToString();
            ctrlCustomers.Icon = Icons.customer64;


            pnlSystemAlertsCard.BackColor = pnlCashSessionCard.FillColor;
            pnlSystemAlertsCard.Radius = Preferences.Theme.Current.BorderRadius;
             
            lblSystemAlertsHeader.Font = SmartFonts.SectionTitle; 

            lblLowStockProductsValue.Font = SmartFonts.BodyText;
            lblLicenseRemainingDaysValue.Font = SmartFonts.BodyText;
            lblInventoryDifferencesValue.Font = SmartFonts.BodyText;
            lblFailedLoginAttemptsValue.Font = SmartFonts.BodyText;
            lblLowStockProductsTitle.Font = SmartFonts.BodyText;
            lblLicenseRemainingDaysTitle.Font = SmartFonts.BodyText;
            lblInventoryDifferenceTitle.Font = SmartFonts.BodyText;
            lblFailedLoginAttemptsTitle.Font = SmartFonts.BodyText;


            pnlCashSessionCard.Radius = Preferences.Theme.Current.BorderRadius;
            pnlCashSessionCard.BackColor = pnlCashSessionCard.FillColor;
             
            lblCashSessionHeader.Font = SmartFonts.SectionTitle; 

            lblCashierValue.Font = SmartFonts.BodyText;
            lblDurationValue.Font = SmartFonts.BodyText;
            lblOpeningCashValue.Font = SmartFonts.BodyText;
            lblSessionStartedAtValue.Font = SmartFonts.BodyText;
            lblCashierTitle.Font = SmartFonts.BodyText;
            lblDurationTitle.Font = SmartFonts.BodyText;
            lblOpeningCashTitle.Font = SmartFonts.BodyText;
            lblSessionStartedAtTitle.Font = SmartFonts.BodyText;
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
            frmShiftReview frm= new frmShiftReview();
            frm.ShowDialog();
        }
    }
}
