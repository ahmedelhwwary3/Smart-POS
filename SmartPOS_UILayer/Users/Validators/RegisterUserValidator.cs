using FluentValidation;
using RepositoryLayer.Repositories.Users.DTOs;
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
           .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$")
           .WithMessage("Password must contain at least one uppercase letter, one lowercase letter, and one number.");
        }
    }
}
