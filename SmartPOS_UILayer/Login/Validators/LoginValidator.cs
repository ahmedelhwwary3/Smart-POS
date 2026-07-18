using FluentValidation;
using RepositoryLayer.Repositories.Authentication.DTOs;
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
        public LoginValidator()
        {
            RuleFor(l => l.UserName)
                .NotEmpty()
                .Length(5, 50);

            RuleFor(l => l.Password)
                .NotEmpty()
                .Length(8, 20);
        }
    }
}
