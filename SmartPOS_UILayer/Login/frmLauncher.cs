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
using SmartPOS_UILayer.Global.Forms;
using SmartPOS_UILayer.POS;
using SmartPOS_UILayer.Dashboard;
using ServiceLayer.CashSessions;

namespace SmartPOS_UILayer.Login
{
    public partial class frmLauncher : frmBase
    {
        private frmDashboard _frmDashboard;
        private frmLogin _frmLogin;
        private bool _userHasOpenShift;
        public event EventHandler OnLogout;
        private readonly ICashSessionService _cashSessionService;

        public frmLauncher(frmLogin frm)
        {
            this.FormClosed += btnLogout_Click;
            InitializeComponent();
            _frmLogin = frm;
            _cashSessionService = ServiceProvider.GetRequiredService<ICashSessionService>();
        }

        protected override async void OnLoad(EventArgs e)
        {     
            SetLanguageKeys();
            lblUser.Text = Session.User.UserName;
            lblRole.Text = Session.User.Role.ToString();
            base.OnLoad(e);
            await HandleUserOptions();
            CustomizeFormControls();
        }

        protected override void CustomizeFormControls()
        {
            pnlHeader.CustomBorderColor = Preferences.Theme.Current.SeparatorColor;
            pnlHeader.CustomBorderThickness = new Padding(0, 0, 0, 2);
            pnlFooter.CustomBorderColor = Preferences.Theme.Current.SeparatorColor;
            pnlFooter.CustomBorderThickness = new Padding(0, 2, 0, 0);

            pnlFooter.BorderRadius = 0;
            pnlHeader.BorderRadius = 0;
            pnlBody.BorderRadius = 0;

            btnDashboard.Cursor = Cursors.Hand;
            btnPOS.Cursor = Cursors.Hand;

            lblPOSDecsription.ForeColor = Preferences.Theme.Current.PrimaryText;
            lblPOSTitle.ForeColor = Preferences.Theme.Current.PrimaryText;
        } 

        protected override void SetLanguageKeys()
        {
            this.Tag = LanguageKeys.DashboardDescription;
            lblDashboardDescription.Tag = LanguageKeys.DashboardDescription;
            lblDashboardTitle.Tag = LanguageKeys.DashboardTitle;
            lblPOSDecsription.Tag = LanguageKeys.POSDescription;
            lblPOSTitle.Tag = LanguageKeys.POSTitle;
            btnExit.Tag = LanguageKeys.Exit;
            btnLogout.Tag = LanguageKeys.Logout;
        }

        private async Task HandleUserOptions()
        {
            // User in this form already has (dashboard & pos) permissions 
            //1. user can use POS if he has open shift or no shift is opened
            _userHasOpenShift = (Session.Cash != null
                && Session.User.Id == Session.Cash.UserId
                && Session.Cash.Status == enCashSessionStatus.Open);

            pnlPOS.Enabled = (_userHasOpenShift
                || Session.Cash == null
                || Session.Cash.Status != enCashSessionStatus.Open);

            pbPOS.Enabled = pnlPOS.Enabled;

            lblPOSDecsription.Tag = (_userHasOpenShift ?
                LanguageKeys.ResumeShift : LanguageKeys.OpenNewShift);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            OnLogout?.Invoke(this, EventArgs.Empty);
            Session.User = null;
            _frmLogin.Show();
            this.Close();
        }

        private void btnPOS_Click(object sender, EventArgs e)
        {
            if (_userHasOpenShift)
            {
                this.Hide();
                frmPOS frm1 = new frmPOS(frmLauncher: this);
                frm1.ShowDialog();
                return;
            }

            this.Hide();
            frmOpenCashSession frm = new frmOpenCashSession(frmLauncher: this);
            frm.ShowDialog();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            frmDashboard frm = new frmDashboard(frmLauncher: this);
            _frmDashboard = frm;
            SubscribeLauncherToDashboradEvents();
            frm.ShowDialog();
        }

        private void SubscribeLauncherToDashboradEvents()
        {
            _frmDashboard.OnCashSessionForceClosed += RefreshData;
            _frmDashboard.OnCashSessionTransfered += RefreshData;
        }

        public async void RefreshData(object sender, EventArgs e)
        {
            Session.Cash = await _cashSessionService.GetLoginCashSessionAsync();
            OnLoad(null);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Exit();
        }
         
    }
}
