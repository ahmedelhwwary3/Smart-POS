using RepositoryLayer.Invoices.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Invoices.DTOs
{
    public class DashboardAlertItem
    {
        public string Title { get; set; }

        public int Count { get; set; } 

        public enDashboardAlertType Type { get; set; }
    }
}
