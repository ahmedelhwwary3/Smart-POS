using Guna.UI2.WinForms.Enums;
using Microsoft.Extensions.Configuration;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences.Theme;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartPOS_UILayer.NewFolder
{
    public partial class frmDashboard : BaseForm
    {
        public frmDashboard()
        {
            InitializeComponent();
        } 

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            lblVersion.Font = GlobalFonts.Footer;
            lblVersion.Text = GetApplicationVersion();
            lblAppName.Text = GetApplicationName();
        }

        private void frmDashboard_Shown(object sender, EventArgs e)
        {
            btnNotifications.FillColor = Color.Transparent; 
            btnSearch.FillColor = Color.Transparent;
              
            btnDashboard.FillColor = Color.Transparent; 
            btnDashboard.HoverState.FillColor = ThemeManager.Current.SidebarHover; 
            btnDashboard.CheckedState.FillColor = ThemeManager.Current.SidebarSelected; 
            btnDashboard.ForeColor = ThemeManager.Current.SidebarText;
             
        }
    }
}
