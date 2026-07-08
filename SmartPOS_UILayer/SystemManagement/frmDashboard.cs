using Guna.UI2.AnimatorNS;
using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Enums;
using Microsoft.Extensions.Configuration;
using SmartPOS_UILayer._Controls;
using SmartPOS_UILayer._Global;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences.Theme;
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

namespace SmartPOS_UILayer.SystemMangement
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
              
            pnlVersion.BackColor = ThemeManager.Current.SidebarBackground; 
            pnlHeader.BackColor = ThemeManager.Current.SurfaceBackground;
            flwNavigation.BackColor= ThemeManager.Current.SidebarBackground;
            pbBigLogo.BackColor = ThemeManager.Current.SidebarBackground;
            btnNotifications.FillColor = Color.Transparent;
            btnSearch.FillColor = Color.Transparent;
            //Cards= ThemeManager.Current.SurfaceBackground;

            PrintMainSeperators(); 

            lblUserRole.ForeColor = GlobalColors.UserRole;
            lblUserName.ForeColor = GlobalColors.UserName;
            lblVersion.Font = GlobalFonts.Footer;
            lblVersion.Text = GetApplicationVersion();
            lblAppName.Text = GetApplicationName(); 
         

            //pnlContent.Controls.Clear();

            //var view = new ProductsView();
            //view.Dock = DockStyle.Fill;

            //pnlContent.Controls.Add(view);
        }

        private void PrintMainSeperators()
        {
            pnlContent.CustomBorderThickness = new Padding(1, 0, 0, 0);
            pnlContent.CustomBorderColor = ThemeManager.Current.BorderColor;

            pnlFooter.CustomBorderThickness = new Padding(0, 1, 0, 0);
            pnlFooter.CustomBorderColor = ThemeManager.Current.BorderColor;

            pnlHeader.CustomBorderThickness = new Padding(0, 0, 0, 1);
            pnlHeader.CustomBorderColor = ThemeManager.Current.BorderColor;
        }
         
    }
}
