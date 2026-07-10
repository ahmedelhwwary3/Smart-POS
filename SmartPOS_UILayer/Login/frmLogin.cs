using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using RepositoryLayer.Authentication.DTOs;
using RepositoryLayer.Authentication.Enums;
using RepositoryLayer.Authentication.Results;
using ServiceLayer.Users;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Helpers;
using SmartPOS_UILayer.Login.Validators;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Language;
using SmartPOS_UILayer.Preferences.Theme;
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

            _userService = ServiceManager.ServiceProvider
                .GetRequiredService<IUserService>();
            _validator = ServiceManager.ServiceProvider
                .GetRequiredService<IValidator<LoginRequest>>();
            ValidationControls = new Dictionary<string, Control>()
            {
                { nameof(LoginRequest.Password),txtPassword},
                { nameof(LoginRequest.UserName),txtUserName}
            };
        }


        private void frmLogin_Load(object sender, EventArgs e)
        {
            lblVersion.Font = GlobalFonts.Footer;
            lblVersion.Text = GetApplicationVersion(); 
            lblTitle.Text = GetApplicationName();
            lblTitle.Font= GlobalFonts.MainTitle;
            lblSubtitle.Font = GlobalFonts.HeaderSubtitle;
        }

        private void frmLogin_Shown(object sender, EventArgs e)
        {
            MinimumSize = new Size(379, 554);
            Size = new Size(379, 554);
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
            if(!validationResult.IsValid)
            {
                ValidationHelper.ShowErrors(
                    validationResult,errorProvider1,this.ValidationControls);
                return;
            } 

            LoginResult loginResult = await _userService.LoginAsync(request);
            GlobalSessions.User = loginResult.User;
            HandleLoginResultCases(loginResult.Status);
            
        }

        private void HandleLoginResultCases(enLoginStatus status)
        {
            switch (status)
            {
                case enLoginStatus.InvalidCredentials:
                    {
                        MessageBox.Show(
                            GlobalMessages.InvalidCredentialsText
                            ,GlobalMessages.InvalidCredentialsCaption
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
                        // Set user preferences 
                        ThemeManager.Set(GlobalSessions.User.Theme);
                        LanguageManager.Set(GlobalSessions.User.Language); 
                        this.Hide();
                        txtPassword.Clear();
                        txtUserName.Clear();

                        // Choose WorkSpace (POS-Dashboard)
                        frmLauncher frm = new frmLauncher(this);
                        frm.ShowDialog();
                        break;
                    }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
         
    }
}
