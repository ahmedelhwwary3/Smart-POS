using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class DashboardFailedLoginAlertItem
    {
        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public int FailedAttemptsCount { get; set; }
    }
}
