using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Authentication.Results;
using ServiceLayer.Users;
using SmartPOS_UILayer.Global;
using RepositoryLayer.Authentication.DTOs;
using RepositoryLayer.Authentication.Enums;
using SmartPOS_UILayer.Preferences;
using SmartPOS_UILayer.Preferences.Theme;
using SmartPOS_UILayer.Preferences.Language;

namespace SmartPOS_UILayer.Login
{
    public partial class frmLogin : BaseForm
    {
        private IUserService _userService;
        public frmLogin()
        {
            InitializeComponent();
            _userService = ServiceManager.ServiceProvider.GetService<IUserService>();
        }


        private void frmLogin_Load(object sender, EventArgs e)
        {
            lblVersion.Font = GlobalFonts.Footer;
            lblVersion.Text = GetApplicationVersion();
            lblAppName.Text = GetApplicationName();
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
                Password= txtPassword.Text.Trim(),
                UserName= txtUserName.Text.Trim()
            };
            LoginResult result = await _userService.LoginAsync(request);

            switch (result.Status)
            {
                case enLoginStatus.InvalidCredentials:
                    {
                        MessageBox.Show("Invalid credentials"
                            ,"Invalid Credentials"
                            ,MessageBoxButtons.OK
                            ,MessageBoxIcon.Error);
                        break;
                    }

                case enLoginStatus.Inactive:
                    {
                        MessageBox.Show("Unauthorized"
                            , "User is not active"
                            , MessageBoxButtons.OK
                            , MessageBoxIcon.Error);
                        break;
                    }

                default:
                    {
                        // Set user preferences
                        GlobalSessions.User = result.User;
                        ThemeManager.Set(GlobalSessions.User.Theme);
                        LanguageManager.Set(GlobalSessions.User.Language);

                        // hide login form
                        this.Hide();

                        // Choose WorkSpace (POS-Dashboard)
                        frmLauncher frm=new frmLauncher();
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
