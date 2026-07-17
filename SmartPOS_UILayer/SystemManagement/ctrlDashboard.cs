using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Suite;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Invoices.DTOs;
using RepositoryLayer.Invoices.Enums;
using ServiceLayer.Invoices;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Preference.Theme;
using SmartPOS_UILayer.Resources;
using SmartPOS_UILayer.SecurityAlerts;
using SmartPOS_UILayer.SystemManagement.ContentControls;
using RepositoryLayer.UserPreferences.Enums;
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

            var dashboard = await _invoiceService.GetDashboardAsync();
            if (dashboard == null)
                throw new Exception("Loading dashboard failed");

            this.BackColor = Preferences.Theme.Current.WindowBackground;
            pnlAlerts.BorderColor=Preferences.Theme.Current.BorderColor;
            pnlAlerts.BorderRadius = Preferences.Theme.Current.BorderRadius;
            pnlAlerts.FillColor = Preferences.Theme.Current.SurfaceBackground;
            string today = Preferences.Language.CurrentMode == enLanguage.English_en ? "\t\ttoday" : "اليوم\t\t";
            Title = "Dashboard";
            Subitle = "SystemOverview";

            ctrlTakeawayInvoices.Title = "TakeawayInvoices";
            ctrlTakeawayInvoices.Value = (dashboard?.Statistics?.TakeawayInvoices)?.ToString() + today;
            ctrlTakeawayInvoices.Icon = Icons.invoice;

            ctrlTakeawaySales.Title = "TakeawaySales";
            ctrlTakeawaySales.Value = (dashboard?.Statistics?.TakeawaySales)?.ToString() + today;
            ctrlTakeawaySales.Icon = Icons.sales;

            ctrlDeliveryInvoices.Title = "DeliveryInvoices";
            ctrlDeliveryInvoices.Value = (dashboard?.Statistics?.DeliveryInvoices)?.ToString() + today;
            ctrlDeliveryInvoices.Icon = Icons.inventory;

            ctrlDeliverySales.Title = "DeliverySales";
            ctrlDeliverySales.Value = (dashboard?.Statistics?.DeliverySales)?.ToString() + today;
            ctrlDeliverySales.Icon = Icons.delivery;

            ctrlNewClients.Title = "NewClients";
            ctrlNewClients.Value = (dashboard?.Statistics?.NewClients)?.ToString() + today;
            ctrlNewClients.Icon = Icons.users;

            lblQuickActions.Font = GlobalFonts.HeaderSubtitle;
            lblQuickActions.ForeColor = Preferences.Theme.Current.SecondaryText;
              
            flwAlerts.Controls.Clear();

            if (dashboard.Alerts.Count == 0)
            {
                var alertRow = new ctrlSmartAlertPanel()
                {
                    BackColor = Preferences?.Theme.Current.WindowBackground ?? Color.Red,
                    Dock = DockStyle.Top,
                    AlertMessage = "NoAlert",
                    ShowAlertIcon = false
                };
                flwAlerts.Controls.Add(alertRow);
            }

            foreach (var alert in dashboard.Alerts)
            {
                var alertRow = new ctrlSmartAlertPanel()
                {
                    BackColor = Preferences?.Theme.Current.WindowBackground ?? Color.Red,
                    Cursor = Cursors.Hand,
                    AlertType = alert.Type,
                    AlertMessage = GetAlertMessage(alert.Title, alert.Count)
                };
                flwAlerts.Controls.Add(alertRow);
                alertRow.Click += Navigate;
            }
        }

        private void Navigate(object sender,EventArgs e)
        {
            if (sender is not ctrlSmartAlertPanel row)
                throw new Exception("Failed to cast ctrlSmartAlertPanel");

            if (row.AlertType == null)
                return;

            switch(row.AlertType)
            {
                case enDashboardAlertType.FailedLogin:
                    {
                        var frm = new frmFailedLoginAlerts();
                        frm.ShowDialog();
                        break;
                    }

                case enDashboardAlertType.LowStock:
                    {
                        var frm = new frmLowStockAlerts();
                        frm.ShowDialog();
                        break;
                    }

                default:
                    {
                        var frm = new frmFailedLoginAlerts();
                        frm.ShowDialog();
                        break;
                    }
            }
        }
        private string GetAlertMessage(string title,int count)
            =>title + " " + count;
    }
}
