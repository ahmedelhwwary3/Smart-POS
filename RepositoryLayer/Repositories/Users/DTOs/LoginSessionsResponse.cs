using RepositoryLayer.Repositories.CashSessions.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Users.DTOs
{
    public class LoginSessionsResponse
    {
        public LoginCashSessionResponse? CashSession { get; set; }
        public UserSessionResponse? UserSession { get; set; }
    }
}
