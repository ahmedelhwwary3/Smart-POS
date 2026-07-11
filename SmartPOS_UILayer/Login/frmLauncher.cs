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
using RepositoryLayer.Users.Enums;
using System.Windows.Forms;
using ServiceLayer.Users;
using Microsoft.Extensions.DependencyInjection;

namespace SmartPOS_UILayer.Login
{
    public partial class frmLauncher : BaseForm
    {
        private readonly frmLogin _frmLogin;
        private readonly IUserService _userService;
        public frmLauncher(frmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm;
            _userService = ServiceManager.ServiceProvider
                .GetRequiredService<IUserService>();
        }

        protected override async void OnLoad(EventArgs e)
        {
            await HandleUserOptions();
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

            btnDashboard.Cursor=Cursors.Hand;
            btnPOS.Cursor = Cursors.Hand;
        }

        private async Task HandleUserOptions()
        {
            bool hasDashboardAccess= (GlobalSessions.User.Permissions & 
                enPermissions.ViewDashboard) == enPermissions.ViewDashboard;
            pnlDashboard.Enabled = hasDashboardAccess;

            bool hasPOSAccess= (GlobalSessions.User.Permissions &
                enPermissions.UsePOS) == enPermissions.UsePOS; 
            pnlPOS.Enabled = hasPOSAccess;

            bool hasOpenShift =await _userService.HasOpenShiftAsync(GlobalSessions.User.Id);
            lblPOSDecsription.Tag = hasOpenShift ? "ResumeShift" : "OpenNewShift"; 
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
