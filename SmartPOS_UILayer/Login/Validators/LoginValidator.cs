using FluentValidation;
using RepositoryLayer.Repositories.Authentication.DTOs;
using SmartPOS_UILayer.Global;
using SmartPOS_UILayer.Preferences.Preferences.Language.Applier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Login.Validators
{
    public class LoginValidator: AbstractValidator<LoginRequest>
    {
        private ILanguageApplier _languageApplier;
        public LoginValidator(ILanguageApplier languageApplier)
        {
            _languageApplier = languageApplier;
            RuleFor(l => l.UserName)
                .NotEmpty()
                .WithMessage(_languageApplier.Get(LanguageKeys.UserNameRequired));

            RuleFor(l => l.Password)
                .NotEmpty()
                .WithMessage(_languageApplier.Get(LanguageKeys.PasswordRequired));
        }
    }
}
