using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Repositories.Users.Enums;
using ServiceLayer.Users;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Preference;
using SmartPOS_UILayer.Preferences.Preference.Theme;
using RepositoryLayer.Repositories.CashSessions.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SmartPOS_UILayer.CashSessions;

namespace SmartPOS_UILayer.Login
{
    public partial class frmLauncher : BaseForm
    {
        private frmLogin _frmLogin;
        private bool _userHasOpenShift;
        public event EventHandler OnLogout;  

        public frmLauncher(frmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm;
        }

        protected override async void OnLoad(EventArgs e)
        { 

            await HandleUserOptions();
            SetLanguageKeys();
            base.OnLoad(e);
            lblUser.Font = GlobalFonts.HeaderTitle;
            lblRole.Font = GlobalFonts.HeaderTitle;
            lblDashboardDescription.Font = GlobalFonts.HeaderSubtitle;
            lblDashboardTitle.Font = GlobalFonts.HeaderTitle;
            lblPOSTitle.Font = GlobalFonts.HeaderTitle;
            lblPOSDecsription.Font = GlobalFonts.HeaderSubtitle;

            lblDashboardDescription.ForeColor = Preferences.Theme.Current.SecondaryText;
            lblDashboardTitle.ForeColor = Preferences.Theme.Current.PrimaryText;
            lblPOSTitle.ForeColor = Preferences.Theme.Current.PrimaryText;
            lblPOSDecsription.ForeColor = Preferences.Theme.Current.SecondaryText;
            lblUser.ForeColor = GlobalColors.UserName;
            lblRole.ForeColor = GlobalColors.UserRole;

            pnlHeader.CustomBorderColor = Preferences.Theme.Current.SeparatorColor;
            pnlHeader.CustomBorderThickness = new Padding(0, 0, 0, 2);
            pnlFooter.CustomBorderColor = Preferences.Theme.Current.SeparatorColor;
            pnlFooter.CustomBorderThickness = new Padding(0, 2, 0, 0);

            btnDashboard.Cursor = Cursors.Hand;
            btnPOS.Cursor = Cursors.Hand;
        }

        protected override void SetLanguageKeys()
        {
            this.Tag= LanguageKeys.DashboardDescription;
            lblDashboardDescription.Tag = LanguageKeys.DashboardDescription;
            lblDashboardTitle.Tag= LanguageKeys.DashboardTitle;
            lblPOSDecsription.Tag= LanguageKeys.POSDescription;
            lblPOSTitle.Tag= LanguageKeys.POSTitle;   
            btnExit.Tag= LanguageKeys.Exit;
            btnLogout.Tag= LanguageKeys.Logout; 
        }

        private async Task HandleUserOptions()
        {
            // User in this form already has (dashboard & pos) permissions 
            //1. user can use POS if he has open shift or no shift is opened
            _userHasOpenShift = Session.Cash!=null
                && Session.User.Id == Session.Cash.UserId
                && Session.Cash.Status == enCashSessionStatus.Open;

            pnlPOS.Enabled = _userHasOpenShift
                || Session.Cash == null 
                || Session.Cash.Status!=enCashSessionStatus.Open;

            lblPOSDecsription.Tag = _userHasOpenShift ? 
                "ResumeShift" : "OpenNewShift"; 
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            OnLogout?.Invoke(this,EventArgs.Empty);
            Session.User = null; 
            _frmLogin.Show();
            this.Close();
        }

        private void btnPOS_Click(object sender, EventArgs e)
        {
            if (_userHasOpenShift)
            {
                frmPOS frm1 = new frmPOS(_frmLogin);
                frm1.ShowDialog();
                return;
            }

            frmOpenNewShift frm = new frmOpenNewShift(_frmLogin);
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
