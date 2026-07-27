using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using RepositoryLayer.Repositories.Authentication.DTOs;
using RepositoryLayer.Repositories.Authentication.Enums;
using RepositoryLayer.Repositories.Authentication.Results;
using RepositoryLayer.Repositories.Users.Enums;
using ServiceLayer.Users;
using SmartPOS_UILayer.CashSessions;
using RepositoryLayer.Repositories.CashSessions.Enums;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Helpers; 
using System.ComponentModel;
using SmartPOS_UILayer.Users;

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
            SetLanguageKeys();
            base.OnLoad(e);
         
            
        }
        protected override void SetLanguageKeys()
        {
            this.Tag= LanguageKeys.Login;
            lblSubtitle.Tag = LanguageKeys.LoginSubtitle;
            lblPassword.Tag = LanguageKeys.Password;
            lblUserName.Tag = LanguageKeys.UserName;
            chkShowPassword.Tag = LanguageKeys.ShowPassword;
            btnExit.Tag = LanguageKeys.Exit;
            btnLogin.Tag = LanguageKeys.Login;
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
            HandleLoginResultCases(loginResult); 
        }

        private void HandleLoginResultCases(LoginResult result)
        {
            switch (result.Status)
            {
                case enLoginStatus.InvalidCredentials:
                    {
                        MessageBox.Show(
                            LanguageApplier.Get(LanguageKeys.InvalidCredentialsText),
                            LanguageApplier.Get(LanguageKeys.InvalidCredentialsTitle),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        break;
                    }

                case enLoginStatus.Inactive:
                    {
                        MessageBox.Show(
                            LanguageApplier.Get(LanguageKeys.InactiveUserText),
                            LanguageApplier.Get(LanguageKeys.InactiveUserTitle),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        break;
                    }

                case enLoginStatus.PasswordExpired:
                    {
                        var dialogResult = MessageBox.Show(
                            LanguageApplier.Get(LanguageKeys.PasswordExpiredText),
                            LanguageApplier.Get(LanguageKeys.PasswordExpiredTitle),
                            MessageBoxButtons.OKCancel,
                            MessageBoxIcon.Warning);

                        if (dialogResult == DialogResult.OK)
                            ShowChangePasswordScreen();

                        break;
                    }

                default: // Succeeded
                    { 
                        HandleLoginScreens(result);
                        break;
                    }
            }
        }
         
        private void HandleLoginScreens(LoginResult result)
        {
            Session.User = result.User;
            Session.Cash = result.Cash;

            HandleUserPreferences();
              
            this.Hide();
            txtPassword.Clear();
            txtUserName.Clear();

            bool hasDashboardPermission =
                Session.User.HasPermission(enPermissions.ViewDashboard);
            bool hasPOSPermission =
                Session.User.HasPermission(enPermissions.UsePOS);

            if (hasDashboardPermission && hasPOSPermission)
            {
                ShowLauncherScreen();
                return;
            }

            if (hasPOSPermission) // POS only
            {
                ShowPOSScreens();
                return;
            }

            if (hasDashboardPermission) // Dashboard only
            {
                ShowDashboardScreen();
                return;
            }
        }

        private void HandleUserPreferences()
        {
            if (Session.User.Theme.HasValue && Session.User.Language.HasValue)
            {
                var language = Session.User.Language.Value;
                var theme = Session.User.Theme.Value;

                Preferences.Language.Set(language);
                Preferences.Theme.Set(theme);

                var preferences = (theme, language);
                Preferences.SaveAllToRegistry(preferences);
            }
        }

        private void ShowDashboardScreen()
        {
            frmDashboard frm=new frmDashboard();
            frm.ShowDialog();
        }

        private void ShowChangePasswordScreen()
        {
            frmChangePassword frm = new frmChangePassword();
            frm.ShowDialog();
        }

        private void ShowOpenNewShiftScreen()
        {
            frmOpenNewShift frm = new frmOpenNewShift(this);
            frm.OnLogout += ApplyPreferencesFromRegistry;
            frm.ShowDialog();
        }

        private void ShowPOSScreens()
        {
            if (Session.Cash!=null && Session.Cash.Status == enCashSessionStatus.Open)
            {
                bool hasUserOpenShift = Session.Cash.UserId == Session.User.Id;
                if (hasUserOpenShift)
                {
                    frmPOS frm = new frmPOS(this);
                    frm.ShowDialog();
                    return;
                }

                // No other user can open shift
                MessageBox.Show(
                  LanguageApplier.Get(LanguageKeys.OpenShiftText),
                  LanguageApplier.Get(LanguageKeys.OpenShiftTitle),
                  MessageBoxButtons.OK,
                  MessageBoxIcon.Error);

                return;
            }

            ShowOpenNewShiftScreen();
        }

        private void ShowLauncherScreen()
        {
            frmLauncher frm = new frmLauncher(this);
            frm.OnLogout += ApplyPreferencesFromRegistry;// No LoginUser Preferences (Registry)
            frm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
         
    }
}
