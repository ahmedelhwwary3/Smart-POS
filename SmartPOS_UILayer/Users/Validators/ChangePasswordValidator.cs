using FluentValidation;
using RepositoryLayer.Repositories.Users.DTOs;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences.Preferences.Language.Applier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryLayer.Helpers;

namespace SmartPOS_UILayer.Users.Validators
{
    public class ChangePasswordValidator:AbstractValidator<ChangePasswordRequest>
    {
        private ILanguageApplier _languageApplier;
        public ChangePasswordValidator(ILanguageApplier languageApplier)
        {
            _languageApplier = languageApplier;
            RuleFor(x => x.CurrentPassword)
                .NotEmpty()
                .WithMessage(_languageApplier.Get(LanguageKeys.CurrentPasswordRequired));

            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage(_languageApplier.Get(LanguageKeys.InvalidUserId));

            RuleFor(x => x.NewPassword)
                .NotEmpty()
                .WithMessage(_languageApplier.Get(LanguageKeys.NewPasswordRequired))
                .Length(8, 20)
                .WithMessage(_languageApplier.Get(LanguageKeys.PasswordPattern))
                .Matches(FormatHelper.Password)
                .WithMessage(_languageApplier.Get(LanguageKeys.PasswordPattern));

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty()
                .WithMessage(_languageApplier.Get(LanguageKeys.ConfirmPasswordRequired))
                .Equal(x => x.NewPassword)
                .WithMessage(_languageApplier.Get(LanguageKeys.NotMatchedPasswordsText));
        }
    }
}
