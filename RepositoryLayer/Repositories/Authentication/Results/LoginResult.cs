using RepositoryLayer.Repositories.Authentication.Enums;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using RepositoryLayer.Repositories.Users.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Authentication.Results
{
    public class LoginResult
    {
        public enLoginStatus Status { get; set; }
        public LoginUserDTO? User { get; set; } 
        public CashSessionDTO? Cash { get; set; }
        public LoginResult(enLoginStatus status, 
            LoginUserDTO? user = null,
            CashSessionDTO? cash=null)
        {
            this.User = user;
            this.Status = status;
            this.Cash= cash;
        }
    }
}
