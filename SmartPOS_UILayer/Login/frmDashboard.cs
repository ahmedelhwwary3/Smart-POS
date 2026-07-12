using Guna.UI2.AnimatorNS;
using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartPOS_UILayer.Controls;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.CashSessions; 
using SmartPOS_UILayer.Inventory;
using SmartPOS_UILayer.People;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Products;
using SmartPOS_UILayer.SystemManagement;
using SmartPOS_UILayer.SystemMangement;
using SmartPOS_UILayer.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SmartPOS_UILayer.Preferences.Preference.Theme;

namespace SmartPOS_UILayer.Login
{
    public partial class frmDashboard : BaseForm
    { 

        public frmDashboard()
        {
            InitializeComponent(); 
        }
         

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e); 
             
            pnlVersion.BackColor = 
                PreferencesManager.ThemeManager.CurrentTheme.SurfaceBackground; 
            pnlHeader.BackColor =
                PreferencesManager.ThemeManager.CurrentTheme.SurfaceBackground;
            flwNavigation.BackColor=
                PreferencesManager.ThemeManager.CurrentTheme.SidebarBackground;
            pbLogoImage.BackColor =
                PreferencesManager.ThemeManager.CurrentTheme.SidebarBackground;

            lblUserRole.ForeColor = GlobalColors.UserRole;
            lblUserName.ForeColor = GlobalColors.UserName;
            lblVersion.Font = GlobalFonts.Footer;
            lblVersion.Text = GetApplicationVersion(); 
            lblAppName.Text = GetApplicationName();
            lblAppName.Font = GlobalFonts.HeaderTitle;

            pnlContent.CustomBorderThickness = new Padding(1, 0, 0, 0);
            pnlContent.CustomBorderColor =
                PreferencesManager.ThemeManager.CurrentTheme.BorderColor;

            pnlFooter.CustomBorderThickness = new Padding(0, 1, 0, 0);
            pnlFooter.CustomBorderColor =
                PreferencesManager.ThemeManager.CurrentTheme.BorderColor;

            pnlHeader.CustomBorderThickness = new Padding(0, 0, 0, 1);
            pnlHeader.CustomBorderColor =
                PreferencesManager.ThemeManager.CurrentTheme.BorderColor;

            //btnDashboard.PerformClick();
            //Navigate();

            //btnDashboard;
            //btnSales;
            //btnReturns;
            //btnInvoices;
            //btnProducts;
            //btnCategories;
            //btnInventory;
            //btnUsers;
            //btnCustomers;
            //btnSuppliers;
            //btnReports;
            //pnlSeperator2;
            //btnSettings;
            //btnSecurityAlerts;
            //btnAuditLogs;


    } 
         
        //private void Navigate()
        //{
        //    pnlContent.Controls.Clear();
        //    if(btnDashboard.Checked)
        //    {
        //        pnlContent.Controls.Add(new ctrlDashboard()
        //        {
        //            Dock = DockStyle.Fill,
        //        });
        //    }
        //    else if (btnSales.Checked)
        //    {
        //        pnlContent.Controls.Add(new ctrlSales()
        //        {
        //            Dock = DockStyle.Fill,
        //        });
        //    }
        //    else if (btnReturns.Checked)
        //    {
        //        pnlContent.Controls.Add(new ctrlReturns()
        //        {
        //            Dock = DockStyle.Fill,
        //        });
        //    }
        //    else if (btnInvoices.Checked)
        //    {
        //        pnlContent.Controls.Add(new ctrlInvoices()
        //        {
        //            Dock = DockStyle.Fill,
        //        });
        //    }
        //    else if (btnProducts.Checked)
        //    {
        //        pnlContent.Controls.Add(new ctrlProducts()
        //        {
        //            Dock = DockStyle.Fill,
        //        });

        //    }
        //    else if (btnCategories.Checked)
        //    {
        //        pnlContent.Controls.Add(new ctrlCategories()
        //        {
        //            Dock = DockStyle.Fill,
        //        });
        //    }
        //    else if (btnInventory.Checked)
        //    {
        //        pnlContent.Controls.Add(new ctrlInventory()
        //        {
        //            Dock = DockStyle.Fill,
        //        });
        //    }
        //    else if (btnUsers.Checked)
        //    {
        //        pnlContent.Controls.Add(new ctrlUsers()
        //        {
        //            Dock = DockStyle.Fill,
        //        });
        //    }
        //    else if (btnCustomers.Checked)
        //    {
        //        pnlContent.Controls.Add(new ctrlCustomers()
        //        {
        //            Dock = DockStyle.Fill,
        //        });

        //    }
        //    else if (btnSuppliers.Checked)
        //    {
        //        pnlContent.Controls.Add(new ctrlSuppliers()
        //        {
        //            Dock = DockStyle.Fill,
        //        });
        //    }
        //    else if (btnReports.Checked)
        //    {
        //        pnlContent.Controls.Add(new ctrlReports()
        //        {
        //            Dock = DockStyle.Fill,
        //        });
        //    }
        //    else if (btnSettings.Checked)
        //    {
        //        pnlContent.Controls.Add(new ctrlSettings()
        //        {
        //            Dock = DockStyle.Fill,
        //        });
        //    }
        //    else if (btnSecurityAlerts.Checked)
        //    {
        //        pnlContent.Controls.Add(new ctrlSecurityAlerts()
        //        {
        //            Dock = DockStyle.Fill,
        //        });
        //    }
        //    else if (btnAuditLogs.Checked)
        //    {
        //        pnlContent.Controls.Add(new ctrlAuditLogs()
        //        {
        //            Dock = DockStyle.Fill,
        //        });
        //    }
        //    pnlContent.CustomBorderThickness = new Padding(1, 0, 0, 0);
        //    pnlContent.CustomBorderColor = PreferencesManager.ThemeManager.CurrentTheme.BorderColor;
        //}
    }
}
