using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RepositoryLayer.Repositories.Authentication.DTOs;
using RepositoryLayer.Repositories.Users.DTOs;
using RepositoryLayer.Repositories.Users.Enums;
using ServiceLayer.Users;
using SmartPOS_UILayer.Global;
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

namespace SmartPOS_UILayer.Users
{
    public partial class frmChangePassword : BaseForm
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

            _userService=ServiceProvider.GetRequiredService<IUserService>();

            ValidationControls = new Dictionary<string, Control>()
            {
                { nameof(ChangePasswordRequest.NewPassword),txtNewPassword},
                { nameof(ChangePasswordRequest.CurrentPassword),txtCurrentPassword}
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
            var dto = new ChangePasswordRequest
            {
                CurrentPassword=lblCurrentPassword.Text.Trim(),
                NewPassword=lblNewPassword.Text.Trim(),
                Id=Session.User.Id
            };
            var validationResult =await _validator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                ValidationHelper.ShowErrors(
                    validationResult,errorProvider1,this.ValidationControls);
            }

            enChangePasswordStatus status = await _userService.ChangePasswordAsync(dto);
            switch (status)
            {
                case enChangePasswordStatus.InvalidLength:
                    {
                        break;
                    }

                case enChangePasswordStatus.UserNotFound:
                    {
                        break;
                    }

                case enChangePasswordStatus.PasswordNotChanged:
                    {
                        break;
                    }
                      
                default: // succeeded
                    {
                        break;
                    }
            }
        }
    }
}
