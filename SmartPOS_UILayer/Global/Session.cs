using Microsoft.Extensions.Configuration;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using RepositoryLayer.Repositories.Users.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Global
{
    public static class Session
    { 
        public static LoginUserResponse? User {  get; set; }

        public static LoginCashSessionResponse? Cash { get; set; }
    }
}
