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
              
            this.TitleTag = "DashboardStatistics";
            this.SubitleTag = "SystemOverview";
            this.BackColor = Preferences.Theme.Current.WindowBackground;

            ctrlTakeawayInvoices.TitleTag = "TakeawayInvoices";
            ctrlTakeawayInvoices.DescriptionTag = "TakeawayInvoicesDescription";
            ctrlTakeawayInvoices.Value = (dashboard.Statistics.Returns).ToString();
            ctrlTakeawayInvoices.Icon = Icons.shopping_64; 

            ctrlTakeawaySales.TitleTag = "TakeawaySales";
            ctrlTakeawaySales.DescriptionTag = "TakeawaySalesDescription";
            ctrlTakeawaySales.Value = (dashboard.Statistics.Sales).ToString("F2");
            ctrlTakeawaySales.Icon = Icons.shopping_64; 

            ctrlDeliveryInvoices.TitleTag = "DeliveryInvoices";
            ctrlDeliveryInvoices.DescriptionTag = "DeliveryInvoicesDescription";
            ctrlDeliveryInvoices.Value = (dashboard.Statistics.Invoices).ToString();
            ctrlDeliveryInvoices.Icon = Icons.shopping_64; 

            ctrlDeliverySales.TitleTag = "DeliverySales";
            ctrlDeliverySales.DescriptionTag = "DeliverySalesDescription";
            ctrlDeliverySales.Value = (dashboard.Statistics.Profits).ToString("F2");
            ctrlDeliverySales.Icon = Icons.shopping_64; 

            ctrlNewCustomers.TitleTag = "NewCustomers";
            ctrlNewCustomers.DescriptionTag = "NewCustomersDescription";
            ctrlNewCustomers.Value = (dashboard.Statistics.Customers).ToString();
            ctrlNewCustomers.Icon = Icons.shopping_64; 
             
            Preferences.ApplyLanguageFromCurrent(this);   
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
