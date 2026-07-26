using RepositoryLayer.Repositories.CashSessions.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Users.DTOs
{
    public class LoginSessionsDTO
    {
        public CashSessionDTO? CashSession { get; set; }
        public UserSessionDTO? UserSession { get; set; }
    }
}
