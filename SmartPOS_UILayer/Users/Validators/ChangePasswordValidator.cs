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
    public class ChangePasswordValidator:AbstractValidator<ChangePasswordRequest>
    {
        public ChangePasswordValidator()
        {
            RuleFor(u => u.CurrentPassword)
           .NotEmpty()
           .Length(8, 20);

            RuleFor(u => u.Id)
           .GreaterThan(0);

            RuleFor(u => u.NewPassword) 
           .NotEmpty()
           .Length(8, 20)
           .Matches(GlobalFormats.Password)
           .WithMessage(LanguageKeys.PasswordPattern);
        }
    }
}
