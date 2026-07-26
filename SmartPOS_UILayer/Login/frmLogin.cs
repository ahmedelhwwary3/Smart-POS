using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using RepositoryLayer.Repositories.Authentication.DTOs;
using RepositoryLayer.Repositories.Authentication.Enums;
using RepositoryLayer.Repositories.Authentication.Results;
using RepositoryLayer.Repositories.Users.Enums;
using ServiceLayer.Users;
using SmartPOS_UILayer.CashSessions;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Helpers; 
using System.ComponentModel;

namespace SmartPOS_UILayer.Login
{
    public partial class frmLogin : BaseForm
    {
        private IUserService _userService;
        private IValidator<LoginRequest> _validator;
        public frmLogin()
        {
            InitializeComponent(); 
        }

        protected override void OnLoad(EventArgs e)
        {  
            _userService = ServiceProvider
                .GetRequiredService<IUserService>();

            _validator = ServiceProvider
                .GetRequiredService<IValidator<LoginRequest>>();

            ValidationControls = new Dictionary<string, Control>()
            {
                { nameof(LoginRequest.Password),txtPassword},
                { nameof(LoginRequest.UserName),txtUserName}
            };

            Preferences?.ApplyAllFromRegistry(this);
            CustomizeFormControls();
            base.OnLoad(e);
         
            
        }

        public void CustomizeFormControls()
        {
            if (Preferences == null)
                return;

            this.BackColor = Preferences.Theme.Current.SurfaceBackground;
            chkShowPassword.ForeColor = Preferences.Theme.Current.PrimaryText;
            lblVersion.Font = GlobalFonts.Footer;
            lblVersion.Text = GetApplicationVersion();
            lblTitle.Text = GetApplicationName();
            lblTitle.Font = GlobalFonts.MainTitle;
            lblSubtitle.Font = GlobalFonts.HeaderTitle;
        }

        public void ApplyPreferencesFromRegistry(object sender,EventArgs args)
        {  
            Preferences.ApplyAllFromRegistry(this);
            CustomizeFormControls();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // null character
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            var request = new LoginRequest()
            {
                Password = txtPassword.Text.Trim(),
                UserName = txtUserName.Text.Trim()
            };

            var validationResult = _validator.Validate(request);
            if (!validationResult.IsValid)
            {
                ValidationHelper.ShowErrors(
                    validationResult, errorProvider1, this.ValidationControls);
                return;
            }

            LoginResult loginResult = await _userService.LoginAsync(request);
            Session.User = loginResult.User;
            Preferences.Theme.Set(Session.User.Theme);
            Preferences.Language.Set(Session.User.Language);
            HandleLoginResultCases(loginResult.Status);

        }

        private void HandleLoginResultCases(enLoginStatus status)
        {
            switch (status)
            {
                case enLoginStatus.InvalidCredentials:
                    {
                        MessageBox.Show(
                            "Invalid credentials"
                            , "Invalid credentials"
                            , MessageBoxButtons.OK
                            , MessageBoxIcon.Error);
                        break;
                    }

                case enLoginStatus.Inactive:
                    {
                        MessageBox.Show(GlobalMessages.InactiveUserText
                            , GlobalMessages.InactiveUserCaption
                            , MessageBoxButtons.OK
                            , MessageBoxIcon.Error);
                        break;
                    }

                default:
                    {
                        var preferences = (Session.User.Theme, Session.User.Language);
                        // Set user preferences 
                        Preferences.SaveAllToRegistry(preferences);
                        this.Hide();
                        txtPassword.Clear();
                        txtUserName.Clear();
                        if ((Session.User.Permissions & enPermissions.UsePOS) == enPermissions.UsePOS)
                        {
                            if ((Session.User.Permissions & enPermissions.ViewDashboard) == enPermissions.ViewDashboard)
                            {
                                ShowLauncherScreens();
                                return;
                            }
                            // Only Cashier (POS)
                            ShowPOSScreens();
                            return;
                        }
                        
                        break;
                    }
            }
        }

        private void ShowDashboardScreen()
        {
            frmDashboard frm=new frmDashboard();
            frm.ShowDialog();
        }

        private void ShowOpenShiftScreen()
        {
            frmOpenShift frm = new frmOpenShift();
            frm.ShowDialog();
        }

        private void ShowPOSScreens()
        {

            frmPOS frm = new frmPOS();
            frm.ShowDialog();
        }

        private void ShowLauncherScreens()
        {
            frmLauncher frm = new frmLauncher(this);
            frm.OnLogout += ApplyPreferencesFromRegistry;
            frm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
         
    }
}
