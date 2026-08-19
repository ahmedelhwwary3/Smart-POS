using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class GetDashboardResponse
    {
        public DashboardSessionStatistics? Statistics { get; set; } 
        public DashboardCashSession? CashSession { get; set; }
        public DashboardSystemAlerts? SystemAlerts { get; set; }
    }
}
