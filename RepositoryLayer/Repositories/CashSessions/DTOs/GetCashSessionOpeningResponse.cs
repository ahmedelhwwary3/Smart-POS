using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.CashSessions.DTOs
{
    public class GetCashSessionOpeningResponse
    {
        public decimal OpeningCash {  get; set; }
        public decimal MaxCashSessionOpeningBalance { get; set; }
    }
}
