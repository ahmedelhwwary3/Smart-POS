using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class DashboardLicenseAlert
    {
        public bool IsExpired => ExpirationDate <= DateTime.UtcNow;

        public int DaysRemaining => (ExpirationDate - DateTime.UtcNow).Days;

        public DateTime ExpirationDate { get; set; } 
    }
}
