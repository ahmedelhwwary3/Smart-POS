using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Repositories.Authentication.DTOs;
using RepositoryLayer.Repositories.Users.DTOs;
using RepositoryLayer.Repositories.Users.Enums;
using ServiceLayer.Users;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Global.Forms;
using SmartPOS_UILayer.Global.Helpers;
using SmartPOS_UILayer.Login;
using SmartPOS_UILayer.Users.Validators;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SmartPOS_UILayer.Users
{
    public partial class frmChangePassword : frmBase
    {
        private readonly frmLogin _frmLogin;
        private readonly IValidator<ChangePasswordRequest> _validator;
        private readonly IUserService _userService;
        public frmChangePassword(frmLogin frmLogin = null)
        {
            InitializeComponent();
            _frmLogin = frmLogin;
            _validator = ServiceProvider
                .GetRequiredService<IValidator<ChangePasswordRequest>>();

            _userService = ServiceProvider.GetRequiredService<IUserService>();

            ValidationControls = new Dictionary<string, Control>()
            {
                { nameof(ChangePasswordRequest.NewPassword),txtNewPassword},
                { nameof(ChangePasswordRequest.CurrentPassword),txtCurrentPassword},
                { nameof(ChangePasswordRequest.ConfirmPassword),txtConfirmPassword}
            };
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
        }

        protected override void SetLanguageKeys()
        {
            this.Tag = LanguageKeys.ChangePasswordForm;
            lblTitle.Tag = LanguageKeys.ChangePasswordForm;

            lblConfirmPassword.Tag = LanguageKeys.ConfirmPassword;
            lblCurrentPassword.Tag = LanguageKeys.CurrentPassword;
            lblNewPassword.Tag = LanguageKeys.NewPassword;

            btnClose.Tag = LanguageKeys.Close;
            btnSave.Tag = LanguageKeys.Save;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            _frmLogin.Show();
            this.Close();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            var request = new ChangePasswordRequest
            {
                CurrentPassword = txtCurrentPassword.Text.Trim(),
                NewPassword = txtNewPassword.Text.Trim(),
                ConfirmPassword = txtConfirmPassword.Text.Trim(),
                Id = Session.User.Id
            };
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                ValidationHelper.ShowErrors(
                    validationResult, errorProvider1, this.ValidationControls);
                return;
            }

            enChangePasswordStatus status = await _userService.ChangePasswordAsync(request);
            HandleChangePasswordCases(status);
        }

        private void HandleChangePasswordCases(enChangePasswordStatus status)
        {
            switch (status)
            {
                case enChangePasswordStatus.InvalidPassword:
                    {
                        errorProvider1.Clear();
                        errorProvider1.SetError(txtCurrentPassword,
                            LanguageKeys.InvalidPasswordPatternCaption);
                        break;
                    }

                case enChangePasswordStatus.NotMatchedPasswords:
                    {
                        errorProvider1.Clear();
                        errorProvider1.SetError(txtConfirmPassword,
                            LanguageKeys.NotMatchedPasswordsCaption);
                        break;
                    }

                case enChangePasswordStatus.IncorrectCurrent:
                    {
                        errorProvider1.Clear();
                        errorProvider1.SetError(txtCurrentPassword,
                            LanguageKeys.IncorrectPasswordCaption);
                        break;
                    }

                case enChangePasswordStatus.UserNotFound:
                    {
                        errorProvider1.Clear();
                        errorProvider1.SetError(txtCurrentPassword,
                            LanguageKeys.UserNotFoundCaption);
                        break;
                    }

                case enChangePasswordStatus.PasswordNotChanged:
                    {
                        errorProvider1.Clear();
                        errorProvider1.SetError(txtCurrentPassword,
                            LanguageKeys.PasswordNotChangedCaption);
                        break;
                    }

                default: // succeeded
                    {
                        errorProvider1.Clear();
                        _frmLogin.Show();
                        this.Close();
                        MessageBox.Show(
                            LanguageApplier.Get(LanguageKeys.PasswordChangedText),
                            LanguageApplier.Get(LanguageKeys.PasswordChangedCaption),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        break;
                    }
            }
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {

        }
    }
}
