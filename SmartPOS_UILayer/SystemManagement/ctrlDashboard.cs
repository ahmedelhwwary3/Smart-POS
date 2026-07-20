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
using SmartPOS_UILayer.Global.Helpers;
using SmartPOS_UILayer.SystemManagement.CardControls;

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

            dashboard.LicenseAlert = LicenseHelper.Test01;
             
            Title = "DashboardStatistics";
            Subitle = "SystemOverview";

            ctrlTakeawayInvoices.Title = "TakeawayInvoices";
            ctrlTakeawayInvoices.Description = "TakeawayInvoicesDescription";
            ctrlTakeawayInvoices.Value = (dashboard.Statistics.TakeawayInvoices).ToString();
            ctrlTakeawayInvoices.Icon = Icons.invoice128; 

            ctrlTakeawaySales.Title = "TakeawaySales";
            ctrlTakeawaySales.Description = "TakeawaySalesDescription";
            ctrlTakeawaySales.Value = (dashboard.Statistics.TakeawaySales).ToString("F2");
            ctrlTakeawaySales.Icon = Icons.sales128; 

            ctrlDeliveryInvoices.Title = "DeliveryInvoices";
            ctrlDeliveryInvoices.Description = "DeliveryInvoicesDescription";
            ctrlDeliveryInvoices.Value = (dashboard.Statistics.DeliveryInvoices).ToString();
            ctrlDeliveryInvoices.Icon = Icons.invoice128; 

            ctrlDeliverySales.Title = "DeliverySales";
            ctrlDeliverySales.Description = "DeliverySalesDescription";
            ctrlDeliverySales.Value = (dashboard.Statistics.DeliverySales).ToString("F2");
            ctrlDeliverySales.Icon = Icons.sales128; 

            ctrlNewCustomers.Title = "NewCustomers";
            ctrlNewCustomers.Description = "NewCustomersDescription";
            ctrlNewCustomers.Value = (dashboard.Statistics.NewCustomers).ToString();
            ctrlNewCustomers.Icon = Icons.customers128;
             
            Preferences.ApplyLanguageFromCurrent(this); 
            FillAlertsInFlowLayoutPanels(dashboard);
            this.BackColor = Preferences.Theme.Current.WindowBackground;

            lblFailedLoginAlerts.BackColor = pnlFailedLoginAlerts.FillColor;
            pnlLoginAlertsHeader.CustomBorderColor = Preferences.Theme.Current.BorderColor;

            lblLicenseAlerts.BackColor = pnlFailedLoginAlerts.FillColor;
            pnlLicenseAlertHeader.CustomBorderColor = Preferences.Theme.Current.BorderColor;

            lblLowStockAlerts.BackColor = pnlFailedLoginAlerts.FillColor;
            pnlLowStockAlertsHeader.CustomBorderColor = Preferences.Theme.Current.BorderColor;
         
            lblFailedLoginAlerts.Font = GlobalFonts.MainTitle; 
            lblFailedLoginAlerts.ForeColor = Preferences.Theme.Current.PrimaryColor;

            lblLicenseAlerts.Font = GlobalFonts.MainTitle;
            lblLicenseAlerts.ForeColor = Preferences.Theme.Current.PrimaryColor;

            lblLowStockAlerts.Font = GlobalFonts.MainTitle;
            lblLowStockAlerts.ForeColor = Preferences.Theme.Current.PrimaryColor;
        }

        private void FillAlertsInFlowLayoutPanels(GetDashboardDTO dashboard)
        {
            FillFailedLoginAlertsInFlowLayoutPanel(dashboard.FailedLoginAlerts);
            FillLowStockAlertsInFlowLayoutPanel(dashboard.LowStockAlerts);
            FillLicenseAlertsInFlowLayoutPanel(dashboard.LicenseAlert);
        }

        private void FillLowStockAlertsInFlowLayoutPanel(List<DashboardLowStockAlertItem>alerts)
        { 
            if (alerts.Count == 0)
            {
                var emptyRow = new ctrlLowStockAlertCard()
                {
                    BackColor = Preferences?.Theme.Current.WindowBackground ?? Color.Red,
                    Dock = DockStyle.Top,
                    EmptyCard = true
                };
                flwLowStockAlerts.Controls.Add(emptyRow);
            }
            else
            {

                foreach (var alert in alerts)
                {
                    var alertRow = new ctrlLowStockAlertCard()
                    {
                        BackColor = Preferences?.Theme.Current.WindowBackground ?? Color.Red,
                        Cursor = Cursors.Hand,  
                        Quantities=(min:alert.MinimumQuantity,quantity:alert.Quantity),
                        Product=alert.ProductName,
                        VariantId=alert.VariantId,
                        Variant=alert.VariantName ,
                        EmptyCard = false
                    };
                    flwLowStockAlerts.Controls.Add(alertRow);
                    alertRow.Click += OpenProductVariantScreen;
                }
            }
        }
        private void FillFailedLoginAlertsInFlowLayoutPanel(List<DashboardFailedLoginAlertItem> alerts)
        {
            if (alerts.Count == 0)
            {
                var emptyRow = new ctrlFailedLoginAlertCard()
                {
                    BackColor = Preferences?.Theme.Current.WindowBackground ?? Color.Red,
                    Dock = DockStyle.Top,
                    EmptyCard = true
                };
                flwFailedLoginAlerts.Controls.Add(emptyRow);
            }
            else
            {

                foreach (var alert in alerts)
                {
                    var alertRow = new ctrlFailedLoginAlertCard()
                    {
                        BackColor = Preferences?.Theme.Current.WindowBackground ?? Color.Red,
                        Cursor = Cursors.Hand, 
                        UserId= alert.UserId,
                        UserName= alert.UserName,
                        AttemptsCount=alert.FailedAttemptsCount,
                        FailedAttemptsText= "Count",
                        EmptyCard =false
                    };
                    flwFailedLoginAlerts.Controls.Add(alertRow);
                    alertRow.Click += OpenFailedLoginScreen;
                }
            }
        } 
        private void FillLicenseAlertsInFlowLayoutPanel(DashboardLicenseAlert alert)
        {
            var alertRow = new ctrlLicenseAlertCard()
            {
                BackColor = Preferences?.Theme.Current.WindowBackground ?? Color.Red,
                IsExpired=alert.IsExpired,
                IsExpiredText="IsExpired",
                DaysRemaining=alert.DaysRemaining,
                DaysRemainingText= "DaysRemaining",
                ExpirationDate= alert.ExpirationDate,
                ExpirationDateText= "ExpirationDate"

            };
            flwLicenseALert.Controls.Add(alertRow); 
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
