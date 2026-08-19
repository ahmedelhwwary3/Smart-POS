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
                .GetDashboardAsync(1 /*Session.CashSession.SessionId*/); 
            dashboard.SystemAlerts.LicenseRemainingDays = LicenseHelper.GetRemainingDays();

            this.TitleTag = "DashboardStatistics";
            this.SubitleTag = "SystemOverview";
            this.BackColor = Preferences.Theme.Current.WindowBackground;

            SetUserControlProberties(dashboard.Statistics); 
            Preferences.ApplyLanguageFromCurrent(this);   
        }

        private void SetUserControlProberties(DashboardSessionStatistics statistics)
        { 

            ctrlProfits.TitleTag = "Profits";
            ctrlProfits.ChangePercentage = statistics.ProfitsChangePercentage;
            ctrlProfits.Value = (statistics.Profits).ToString("F2");
            ctrlProfits.Icon = Icons.profits;

            ctrlReturns.TitleTag = "Returns";
            ctrlReturns.ChangePercentage = statistics.ReturnsChangePercentage;  
            ctrlReturns.Value = (statistics.Returns).ToString("F2");
            ctrlReturns.Icon = Icons.returns64;

            ctrlSales.TitleTag = "Sales";
            ctrlSales.ChangePercentage = statistics.SalesChangePercentage;
            ctrlSales.Value = (statistics.Sales).ToString("F2");
            ctrlSales.Icon = Icons.sales64;

            ctrlInvoices.TitleTag = "Invoices";
            ctrlInvoices.ChangePercentage = statistics.InvoicesChangePercentage;
            ctrlInvoices.Value = (statistics.Invoices).ToString();
            ctrlInvoices.Icon = Icons.invoice_64;

            ctrlCustomers.TitleTag = "Customers";
            ctrlCustomers.ChangePercentage = statistics.CustomersChangePercentage;
            ctrlCustomers.Value = (statistics.Customers).ToString();
            ctrlCustomers.Icon = Icons.customer64; 

        }

        private void OpenFailedLoginScreen(object sender,EventArgs e)
        {
            if (sender is not ctrlFailedLoginAlertCard card)
                throw new Exception("Failed to cast ctrlFailedLoginAlertCard");

            frmFailedLoginAlerts frm = new frmFailedLoginAlerts();
            frm.ShowDialog(); 
        } 

        private void OpenProductVariantScreen(object sender, EventArgs e)
        {
            if (sender is not ctrlLowStockAlertCard card)
                throw new Exception("Failed to cast ctrlLowStockAlertCard");

            frmProducts frm = new frmProducts(card.VariantId);
            frm.ShowDialog();
        }
    }
}
