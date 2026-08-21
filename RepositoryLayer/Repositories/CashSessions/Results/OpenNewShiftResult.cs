using RepositoryLayer.Repositories.Authentication.Enums;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using RepositoryLayer.Repositories.CashSessions.Enums;
using RepositoryLayer.Repositories.Users.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.CashSessions.Results
{
    public class OpenNewShiftResult
    {
        public enOpenNewShiftStatus Status { get; set; } 
        public LoginCashSessionResponse? Cash { get; set; }
        public OpenNewShiftResult(
            enOpenNewShiftStatus status, 
            LoginCashSessionResponse? cash = null)
        { 
            this.Status = status;
            this.Cash = cash;
        }
    }
}
