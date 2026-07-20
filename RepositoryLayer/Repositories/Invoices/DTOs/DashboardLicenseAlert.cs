using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class DashboardLicenseAlert
    {
        public bool IsExpired { get; }

        public int DaysRemaining { get; }

        public DateTime ExpirationDate { get; set; }

        public DashboardLicenseAlert()
        {
            IsExpired = ExpirationDate <= DateTime.UtcNow;
            DaysRemaining = (ExpirationDate - DateTime.UtcNow).Days;
        }
    }
}
