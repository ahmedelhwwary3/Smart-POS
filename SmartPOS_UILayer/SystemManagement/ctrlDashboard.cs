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
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer.SystemMangement
{
    public partial class ctrlDashboard : BaseDashboardUserControl
    {
        private readonly IInvoiceService _invoiceService;

        private readonly IPreferencesManager _preferencesManager =
            ServiceManager.ServiceProvider.GetRequiredService<IPreferencesManager>();

        public ctrlDashboard()
        {
            InitializeComponent(); 
            _invoiceService = ServiceManager.ServiceProvider
                .GetRequiredService<IInvoiceService>();
        }

        private void ctrlDashboard_Load(object sender, EventArgs e)
        {
            var dashboard = _invoiceService.GetDashboardAsync().Result;// await
            string today = " today";
            Title = "Dashboard";
            Subitle = "SystemOverview";
            ctrlInvoices.Title = "Invoices";
            ctrlInvoices.Value = (dashboard.Statistics.TodayTakeaway).ToString()+today;
            ctrlInvoices.Icon =Icons.invoice;

            flwAlerts.Controls.Clear();


            if (dashboard.Alerts.Count == 0)
            {
                var alertRow = new ctrlSmartAlertPanel()
                {
                    BackColor = _preferencesManager.ThemeManager.CurrentTheme.WindowBackground,
                    AlertMessage = "NoAlert",
                    ShowAlertIcon = false
                };
                flwAlerts.Controls.Add(alertRow);
            }

            foreach (var alert in dashboard.Alerts)
            {
                var alertRow = new ctrlSmartAlertPanel()
                {
                    BackColor = _preferencesManager.ThemeManager.CurrentTheme.WindowBackground,
                    Cursor = Cursors.Hand,
                    AlertType = alert.Type,
                    AlertMessage=GetAlertMessage(alert.Title,alert.Count)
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
