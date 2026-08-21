using RepositoryLayer.Repositories.CashSessions.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.CashSessions.DTOs
{
    public class GetCurrentCashSessionResponse
    {
        public string CashierName { get; set; }
        public decimal OpeningCash { get; set; }
        public DateTime OpenedAt { get; set; }
        public TimeSpan Duration { get; set; }
        public enCashSessionStatus Status { get; set; }
        public int InvoicesCount { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalReturns { get; set; }
    }
}
