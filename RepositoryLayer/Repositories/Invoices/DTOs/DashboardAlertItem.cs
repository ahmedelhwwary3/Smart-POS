using RepositoryLayer.Repositories.Invoices.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class DashboardAlertItem
    {
        public string Title { get; set; }

        public int Count { get; set; } 

        public enDashboardAlertType Type { get; set; }
    }
}
