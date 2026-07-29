using FluentValidation;
using RepositoryLayer.Repositories.Users.DTOs;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Users.Validators
{
    public class RegisterUserValidator:AbstractValidator<RegisterUserRequest>
    {
        public RegisterUserValidator()
        {
            RuleFor(u=>u.Password)
           .NotEmpty()
           .Length(8,20)
           .Matches(GlobalFormats.Password)
           .WithMessage(LanguageKeys.PasswordPattern);
        }
    }
}
