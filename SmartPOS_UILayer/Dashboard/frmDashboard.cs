using Guna.UI2.AnimatorNS;
using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Repositories.Users.Enums;
using SmartPOS_UILayer.AuditLogs;
using SmartPOS_UILayer.CashSessions;
using SmartPOS_UILayer.Categories;
using SmartPOS_UILayer.Controls;
using SmartPOS_UILayer.Customers;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Forms;
using SmartPOS_UILayer.Inventory;
using SmartPOS_UILayer.Login;
using SmartPOS_UILayer.Products;
using SmartPOS_UILayer.Reports;
using SmartPOS_UILayer.Settings;
using SmartPOS_UILayer.Suppliers;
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

namespace SmartPOS_UILayer.Dashboard
{
    public partial class frmDashboard : frmBase
    {
        public event EventHandler OnBackRequested;
        public event EventHandler OnCashSessionForceClosed;
        public event EventHandler OnCashSessionTransfered;
        private readonly frmLauncher _frmLauncher;
        private readonly frmLogin _frmLogin;
        public frmDashboard(
            frmLogin frmLogin=null,
            frmLauncher frmLauncher = null)
        {
            InitializeComponent();
            this.FormClosed += btnClose_Click;
            _frmLogin = frmLogin;
            _frmLauncher = frmLauncher;
        }

        protected override void SetLanguageKeys()
        {
            btnDashboard.Tag = LanguageKeys.DashboardTitle;
            btnAuditLogs.Tag = LanguageKeys.AuditLogs;  
            btnCashSession.Tag = LanguageKeys.CashSession;
            btnCategories.Tag = LanguageKeys.Categories;
            btnCustomers.Tag = LanguageKeys.Customers;
            btnInventory.Tag = LanguageKeys.Inventory;
            btnClose.Tag = LanguageKeys.Close;
            btnProducts.Tag = LanguageKeys.Products; 
            btnReports.Tag = LanguageKeys.Reports;
            btnSettings.Tag = LanguageKeys.Settings;
            btnSuppliers.Tag = LanguageKeys.Suppliers;
            btnUsers.Tag = LanguageKeys.Users; 
        }
        protected override void OnLoad(EventArgs e)
        {  
            ShowPermittedNavigations(); 
            SetUserData();
            CustomizeFormControls();
            SetLanguageKeys();
            Preferences.ApplyLanguageFromCurrent(this);
            btnDashboard.PerformClick();
            base.OnLoad(e);
        }

        private void SetUserData()
        {
            lblUserName.Text = Session.User.UserName;
            lblUserRole.Text = Session.User.Role.ToString();
        }

        private void ShowPermittedNavigations()
        {
            btnUsers.Visible = Session.User.HasPermission(enPermissions.ViewUsers);
            btnProducts.Visible = Session.User.HasPermission(enPermissions.ViewProducts);
            btnCategories.Visible = Session.User.HasPermission(enPermissions.ViewCategories);
            btnInventory.Visible = Session.User.HasPermission(enPermissions.ViewInventory);
            btnCustomers.Visible = Session.User.HasPermission(enPermissions.ViewCustomers);
            btnSuppliers.Visible = Session.User.HasPermission(enPermissions.ViewSuppliers);
            btnReports.Visible = Session.User.HasPermission(enPermissions.ViewReports);
            btnSettings.Visible = Session.User.HasPermission(enPermissions.ViewSettings);
            btnAuditLogs.Visible = Session.User.HasPermission(enPermissions.ViewAuditLogs);
            btnCashSession.Visible = Session.User.HasPermission(enPermissions.ViewCashSession);
            btnDashboard.Visible = Session.User.HasPermission(enPermissions.ViewDashboard);
        }

        protected override void CustomizeFormControls()
        {
            pnlSearch.BorderThickness = 0;
            pnlLogo.BorderThickness = 0;
            pnlUser.BorderThickness = 0;

            pnlSearch.BorderRadius = 0;
            pnlLogo.BorderRadius = 0;
            pnlUser.BorderRadius = 0;

            pnlFooter.BackColor =
                Preferences.Theme.Current.SurfaceBackground;
            pnlHeader.BackColor =
                Preferences.Theme.Current.SurfaceBackground;
            flwNavigation.BackColor =
                Preferences.Theme.Current.SidebarBackground;

            btnClose.ForeColor =
                Preferences.Theme.Current.PrimaryText;

            lblVersion.Font = SmartFonts.Caption;
            lblVersion.Text = GetApplicationVersion();
            lblAppName.Text = GetApplicationName();
            lblAppName.Font = SmartFonts.SectionTitle;
            lblWhatsApp.Text = GetDeveloperWhatsApp();
            lblDevelopedBy.Text = GetDeveloperName();
            lblEmail.Text = GetDeveloperEmail();

            pnlContent.CustomBorderThickness = new Padding(1, 0, 0, 0);
            pnlContent.CustomBorderColor =
                Preferences.Theme.Current.BorderColor;

            pnlFooter.CustomBorderThickness = new Padding(0, 1, 0, 0);
            pnlFooter.CustomBorderColor =
                Preferences.Theme.Current.BorderColor;

            pnlHeader.CustomBorderThickness = new Padding(0, 0, 0, 1);
            pnlHeader.CustomBorderColor =
                Preferences.Theme.Current.BorderColor;
        }

        private void Navigate()
        {
            pnlContent.Controls.Clear();
            if (btnDashboard.Checked)
            {
                pnlContent.Controls.Add(new navDashboard()
                {
                    Dock = DockStyle.Fill,
                });
            }
            else if (btnCashSession.Checked)
            {
                var navCashSession = new navCashSession();
                navCashSession.OnForceClose += OnCashSessionForceClosed;
                navCashSession.OnTransfered += OnCashSessionTransfered;
                navCashSession.Dock= DockStyle.Fill;
                pnlContent.Controls.Add(navCashSession);
            } 
            else if (btnProducts.Checked)
            {
                pnlContent.Controls.Add(new navProducts()
                {
                    Dock = DockStyle.Fill,
                });

            }
            else if (btnCategories.Checked)
            {
                pnlContent.Controls.Add(new navCategories()
                {
                    Dock = DockStyle.Fill,
                });
            }
            else if (btnInventory.Checked)
            {
                pnlContent.Controls.Add(new navInventory()
                {
                    Dock = DockStyle.Fill,
                });
            }
            else if (btnUsers.Checked)
            {
                pnlContent.Controls.Add(new navUsers()
                {
                    Dock = DockStyle.Fill,
                });
            }
            else if (btnCustomers.Checked)
            {
                pnlContent.Controls.Add(new navCustomers()
                {
                    Dock = DockStyle.Fill,
                });

            }
            else if (btnSuppliers.Checked)
            {
                pnlContent.Controls.Add(new navSuppliers()
                {
                    Dock = DockStyle.Fill,
                });
            }
            else if (btnReports.Checked)
            {
                pnlContent.Controls.Add(new navReports()
                {
                    Dock = DockStyle.Fill,
                });
            }
            else if (btnSettings.Checked)
            {
                pnlContent.Controls.Add(new navSettings()
                {
                    Dock = DockStyle.Fill,
                });
            } 
            else if (btnAuditLogs.Checked)
            {
                pnlContent.Controls.Add(new navAuditLogs()
                {
                    Dock = DockStyle.Fill,
                });
            }
            pnlContent.CustomBorderThickness = new Padding(1, 0, 0, 0);
            pnlContent.CustomBorderColor = Preferences.Theme.Current.BorderColor;
        }
          
        private void btnSidebarNavigation_Click(object sender, EventArgs e)
        {
            Navigate();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            OnBackRequested?.Invoke(this, EventArgs.Empty); 
            if (_frmLauncher != null)
            {
                _frmLauncher.Refresh();
                _frmLauncher.Show(); 
            }
            else
            {
                Session.User = null;
                _frmLogin.Show();
            }
            this.Close();
        }
    }
}
