using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Global
{
    public class LanguageKeys
    {
        #region MBOX
        public const string InvalidCredentialsTitle = nameof(InvalidCredentialsTitle);
        public const string InvalidCredentialsText = nameof(InvalidCredentialsText);

        public const string InactiveUserTitle = nameof(InactiveUserTitle);
        public const string InactiveUserText = nameof(InactiveUserText);

        public const string PasswordExpiredTitle = nameof(PasswordExpiredTitle);
        public const string PasswordExpiredText = nameof(PasswordExpiredText);

        public const string OpenShiftTitle = nameof(OpenShiftTitle);
        public const string OpenShiftText = nameof(OpenShiftText);
        public const string ExitAppText = nameof(ExitAppText);
        #endregion

        #region frmLogin
        public const string Login = nameof(Login);
        public const string UserName = nameof(UserName);
        public const string Password = nameof(Password);
        public const string ShowPassword = nameof(ShowPassword);
        public const string Exit = nameof(Exit);
        public const string LoginSubtitle = nameof(LoginSubtitle);
        #endregion


        #region frmLauncher
        public const string Logout = nameof(Logout);
        public const string POSTitle = nameof(POSTitle);
        public const string POSDescription = nameof(POSDescription);
        public const string DashboardDescription = nameof(DashboardDescription);
        public const string DashboardTitle = nameof(DashboardTitle); 
        #endregion
    }
}
