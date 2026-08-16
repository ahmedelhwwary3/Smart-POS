using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class DashboardCashSession
    {
        public string CashierName { get; set; }
        public decimal OpeningCash { get; set; }
        public TimeOnly StartedAt { get; set; }
        public TimeSpan Duration => (TimeOnly.FromDateTime(DateTime.UtcNow) - StartedAt);
    }
}
