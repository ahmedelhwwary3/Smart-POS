using RepositoryLayer.Repositories.CashSessions.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.CashSessions.DTOs
{
    public class LoginCashSessionResponse
    {
        public int SessionId { get; set; }

        public int UserId { get; set; }

        public DateTime OpenedAt { get; set; }

        public DateTime? ClosedAt { get; set; }

        public enCashSessionStatus Status { get; set; }
    }
}
