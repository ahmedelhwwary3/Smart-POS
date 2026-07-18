using RepositoryLayer.Repositories.Authentication.Enums;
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
        public UserSessionDTO? User { get; set; }
        public LoginResult(enLoginStatus status, UserSessionDTO? user = null)
        {
            this.User = user;
            this.Status = status;
        }
    }
}
