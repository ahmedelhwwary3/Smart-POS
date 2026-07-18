using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class DashboardFailedLoginDatailsItem
    {
        public long AuditId { get; set; }

        public DateTime AttemptedAt { get; set; }

        public string? Details { get; set; }
    }
}
