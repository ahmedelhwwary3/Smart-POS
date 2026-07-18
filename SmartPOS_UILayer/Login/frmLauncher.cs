using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Repositories.Users.Enums;
using ServiceLayer.Users;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Preference;
using SmartPOS_UILayer.Preferences.Preference.Theme;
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
        private frmLogin _frmLogin;
        private IUserService _userService; 
        public event EventHandler OnLogout;  

        public frmLauncher(frmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm;
        }

        protected override async void OnLoad(EventArgs e)
        {
            _userService = ServiceProvider
                .GetRequiredService<IUserService>();

            await HandleUserOptions();
            base.OnLoad(e);
            lblWelcomeUser.Font = GlobalFonts.HeaderTitle;
            lblRole.Font = GlobalFonts.HeaderTitle;
            lblDashboardDescription.Font = GlobalFonts.HeaderSubtitle;
            lblDashboardTitle.Font = GlobalFonts.HeaderTitle;
            lblPOSTitle.Font = GlobalFonts.HeaderTitle;
            lblPOSDecsription.Font = GlobalFonts.HeaderSubtitle;

            lblDashboardDescription.ForeColor = Preferences.Theme.Current.SecondaryText;
            lblDashboardTitle.ForeColor = Preferences.Theme.Current.PrimaryText;
            lblPOSTitle.ForeColor = Preferences.Theme.Current.PrimaryText;
            lblPOSDecsription.ForeColor = Preferences.Theme.Current.SecondaryText;
            lblWelcomeUser.ForeColor = GlobalColors.UserName;
            lblRole.ForeColor = GlobalColors.UserRole;

            pnlHeader.CustomBorderColor = Preferences.Theme.Current.SeparatorColor;
            pnlHeader.CustomBorderThickness = new Padding(0, 0, 0, 2);
            pnlFooter.CustomBorderColor = Preferences.Theme.Current.SeparatorColor;
            pnlFooter.CustomBorderThickness = new Padding(0, 2, 0, 0);

            btnDashboard.Cursor = Cursors.Hand;
            btnPOS.Cursor = Cursors.Hand;
        }

        private async Task HandleUserOptions()
        {
            bool hasDashboardAccess = (Session.User.Permissions &
                enPermissions.ViewDashboard) == enPermissions.ViewDashboard;
            pnlDashboard.Enabled = hasDashboardAccess;

            bool hasPOSAccess = (Session.User.Permissions &
                enPermissions.UsePOS) == enPermissions.UsePOS;
            pnlPOS.Enabled = hasPOSAccess;

            bool hasOpenShift = await _userService.HasOpenShiftAsync(Session.User.Id);
            lblPOSDecsription.Tag = hasOpenShift ? "ResumeShift" : "OpenNewShift";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            OnLogout?.Invoke(this,new EventArgs());
            Session.User = null; 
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

        private void btnExit_Click(object sender, EventArgs e)
        {
            Exit();
        }
    }
}
