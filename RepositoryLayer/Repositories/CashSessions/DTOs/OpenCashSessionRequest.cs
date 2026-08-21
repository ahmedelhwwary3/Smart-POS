using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.CashSessions.DTOs
{
    public class OpenCashSessionRequest
    {
        public int UserId { get; set; }

        public decimal OpeningCash {  get; set; }
    }
}
