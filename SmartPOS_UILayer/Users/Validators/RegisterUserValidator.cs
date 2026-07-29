using FluentValidation;
using RepositoryLayer.Helpers;
using RepositoryLayer.Repositories.Users.DTOs;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences.Preferences.Language.Applier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Users.Validators
{
    public class RegisterUserValidator:AbstractValidator<RegisterUserRequest>
    {
        private ILanguageApplier _languageApplier;
        public RegisterUserValidator(ILanguageApplier languageApplier)
        {
            _languageApplier = languageApplier;
            RuleFor(u => u.Password)
                  .NotEmpty()
                  .WithMessage(_languageApplier.Get(LanguageKeys.PasswordRequired))
                  .Length(8, 20)
                  .WithMessage(_languageApplier.Get(LanguageKeys.PasswordLength))
                  .Matches(FormatHelper.Password)
                  .WithMessage(_languageApplier.Get(LanguageKeys.PasswordPattern));
        }
    }
}
