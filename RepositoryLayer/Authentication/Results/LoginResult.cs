using RepositoryLayer.Authentication.Enums;
using RepositoryLayer.Users.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Authentication.Results
{
    public class LoginResult
    {
        public enLoginStatus Status { get; set; }
        public UserSessionDTO? User { get; set; }
        public LoginResult(enLoginStatus status, UserSessionDTO? user = null)
        {
            this.User = User;
            this.Status = status;
        }
    }
}
