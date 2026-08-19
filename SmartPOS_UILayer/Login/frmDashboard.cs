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
using RepositoryLayer.Repositories.Users.Enums;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SmartPOS_UILayer.Preferences.Preference.Theme;

namespace SmartPOS_UILayer.Login
{
    public partial class frmDashboard : BaseForm
    {
        public event EventHandler OnLogout;
        private readonly frmLauncher _frmLauncher;
        private readonly frmLogin _frmLogin;
        public frmDashboard(
            frmLogin frmLogin=null,
            frmLauncher frmLauncher = null)
        {
            InitializeComponent();
            _frmLogin = frmLogin;
            _frmLauncher = frmLauncher;
        }

        protected override void SetLanguageKeys()
        {
            btnDashboard.Tag = LanguageKeys.Dashboard;
            btnAuditLogs.Tag = LanguageKeys.AuditLogs;  
            btnCashSession.Tag = LanguageKeys.CashSession;
            btnCategories.Tag = LanguageKeys.Categories;
            btnCustomers.Tag = LanguageKeys.Customers;
            btnInventory.Tag = LanguageKeys.Inventory;
            btnLogout.Tag = LanguageKeys.Logout;
            btnProducts.Tag = LanguageKeys.Products;
            btnReports.Tag = LanguageKeys.Reports;
            btnSettings.Tag = LanguageKeys.Settings;
            btnSuppliers.Tag = LanguageKeys.Suppliers;
            btnUsers.Tag = LanguageKeys.Users; 
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            CustomizeFormControls();
            SetLanguageKeys();
            btnDashboard.PerformClick();
            ShowPermittedNavigations();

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

        private void CustomizeFormControls()
        {
            pnlFooter.BackColor =
                Preferences.Theme.Current.SurfaceBackground;
            pnlHeader.BackColor =
                Preferences.Theme.Current.SurfaceBackground;
            flwNavigation.BackColor =
                Preferences.Theme.Current.SidebarBackground;

            btnLogout.ForeColor =
                Preferences.Theme.Current.PrimaryText;

            lblVersion.Font = SmartFonts.Caption;
            lblVersion.Text = GetApplicationVersion();
            lblAppName.Text = GetApplicationName();
            lblAppName.Font = SmartFonts.SectionTitle;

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
                pnlContent.Controls.Add(new ctrlDashboard()
                {
                    Dock = DockStyle.Fill,
                });
            }
            else if (btnCashSession.Checked)
            {
                pnlContent.Controls.Add(new ctrlSales()
                {
                    Dock = DockStyle.Fill,
                });
            } 
            else if (btnProducts.Checked)
            {
                pnlContent.Controls.Add(new ctrlProducts()
                {
                    Dock = DockStyle.Fill,
                });

            }
            else if (btnCategories.Checked)
            {
                pnlContent.Controls.Add(new ctrlCategories()
                {
                    Dock = DockStyle.Fill,
                });
            }
            else if (btnInventory.Checked)
            {
                pnlContent.Controls.Add(new ctrlInventory()
                {
                    Dock = DockStyle.Fill,
                });
            }
            else if (btnUsers.Checked)
            {
                pnlContent.Controls.Add(new ctrlUsers()
                {
                    Dock = DockStyle.Fill,
                });
            }
            else if (btnCustomers.Checked)
            {
                pnlContent.Controls.Add(new ctrlCustomers()
                {
                    Dock = DockStyle.Fill,
                });

            }
            else if (btnSuppliers.Checked)
            {
                pnlContent.Controls.Add(new ctrlSuppliers()
                {
                    Dock = DockStyle.Fill,
                });
            }
            else if (btnReports.Checked)
            {
                pnlContent.Controls.Add(new ctrlReports()
                {
                    Dock = DockStyle.Fill,
                });
            }
            else if (btnSettings.Checked)
            {
                pnlContent.Controls.Add(new ctrlSettings()
                {
                    Dock = DockStyle.Fill,
                });
            } 
            else if (btnAuditLogs.Checked)
            {
                pnlContent.Controls.Add(new ctrlAuditLogs()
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

        private void btnLogout_Click(object sender, EventArgs e)
        {
            OnLogout?.Invoke(this, EventArgs.Empty); 
            if (_frmLauncher != null)
            {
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
