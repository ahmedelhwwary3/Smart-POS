using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class DashboardSystemAlerts
    {
        public int LowStockProducts { get; set; }
        public int FailedLoginAttempts { get; set; }
        public bool LicenseRemainingDays { get; set; }
        public int InventoryDifferences { get; set; }

    }
}
