using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Invoices.DTOs
{
    public class DashboardStatistics
    {
        public decimal TodaySales { get; set; }

        public decimal TodayTakeaway { get; set; }

        public decimal AvailableProducts { get; set; }

        public decimal TodayDelivery { get; set; }
    }
}
