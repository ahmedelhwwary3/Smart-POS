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

namespace SmartPOS_UILayer.Login
{
    public partial class frmLauncher : BaseForm
    {
        private readonly frmLogin _frmLogin;
        public frmLauncher(frmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm; 
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
          
            lblWelcomeUser.Font = GlobalFonts.HeaderTitle;
            lblRole.Font = GlobalFonts.HeaderSubtitle;
            lblDashboardDescription.Font = GlobalFonts.HeaderSubtitle;
            lblDashboardTitle.Font = GlobalFonts.HeaderTitle;
            lblPOSTitle.Font = GlobalFonts.HeaderTitle;
            lblPOSDecsription.Font = GlobalFonts.HeaderSubtitle;
             
            lblDashboardDescription.ForeColor = ThemeManager.Current.SecondaryText;
            lblDashboardTitle.ForeColor = ThemeManager.Current.PrimaryText;
            lblPOSTitle.ForeColor = ThemeManager.Current.PrimaryText;
            lblPOSDecsription.ForeColor = ThemeManager.Current.SecondaryText;
            lblWelcomeUser.ForeColor = GlobalColors.UserName;
            lblRole.ForeColor = GlobalColors.UserRole;

            pnlHeader.CustomBorderColor = ThemeManager.Current.SeparatorColor;
            pnlHeader.CustomBorderThickness = new Padding(0, 0, 0, 2);
            pnlFooter.CustomBorderColor = ThemeManager.Current.SeparatorColor;
            pnlFooter.CustomBorderThickness = new Padding(0, 2, 0, 0);
        }


        private void btnLogout_Click(object sender, EventArgs e)
        {
            _frmLogin.Show();
            this.Close();
        }
         
        private void btnPOS_Click(object sender, EventArgs e)
        {
            frmPOS frm = new frmPOS();
            frm.ShowDialog();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            frmDashboard frm = new frmDashboard();
            frm.ShowDialog();
        }
    }
}
