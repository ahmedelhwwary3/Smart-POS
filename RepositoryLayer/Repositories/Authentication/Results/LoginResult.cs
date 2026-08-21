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
        public LoginUserResponse? User { get; set; } 
        public LoginCashSessionResponse? Cash { get; set; }
        public LoginResult(enLoginStatus status, 
            LoginUserResponse? user = null,
            LoginCashSessionResponse? cash=null)
        {
            this.User = user;
            this.Status = status;
            this.Cash= cash;
        }
    }
}
