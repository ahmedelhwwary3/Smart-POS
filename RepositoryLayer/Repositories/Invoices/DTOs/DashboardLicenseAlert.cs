using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class DashboardLicenseAlert
    {
        public bool IsExpired { get; set; }

        public DateTime ExpirationDate { get; set; }

        public int DaysRemaining { get; set; }

        public string Message { get; set; } 
    }
}
