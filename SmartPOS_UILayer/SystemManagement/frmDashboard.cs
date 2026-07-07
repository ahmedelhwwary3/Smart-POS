using Guna.UI2.AnimatorNS;
using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Enums;
using Microsoft.Extensions.Configuration;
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

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            lblVersion.Font = GlobalFonts.Footer;
            lblVersion.Text = GetApplicationVersion();
            lblAppName.Text = GetApplicationName();
            pnlContent.FillColor = ThemeManager.Current.SurfaceBackground;

            pnlSeperator1.FillColor = ThemeManager.Current.SeparatorColor;
            pnlSeperator2.FillColor = ThemeManager.Current.SeparatorColor;
            pnlSeperator3.FillColor = ThemeManager.Current.SeparatorColor;
            pnlSeperator4.FillColor = ThemeManager.Current.SeparatorColor;
            pnlSeperator5.FillColor = ThemeManager.Current.SeparatorColor;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            btnNotifications.FillColor = Color.Transparent;
            btnSearch.FillColor = Color.Transparent;
            lblUserRole.ForeColor = GlobalColors.UserRole;
            lblUserName.ForeColor = GlobalColors.UserName;




            //pnlContent.Controls.Clear();

            //var view = new ProductsView();
            //view.Dock = DockStyle.Fill;

            //pnlContent.Controls.Add(view);
        }

         
    }
}
