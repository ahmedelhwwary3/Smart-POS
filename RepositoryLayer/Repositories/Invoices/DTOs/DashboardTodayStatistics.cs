using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class DashboardTodayStatistics
    { 

        public decimal TakeawayInvoices { get; set; }

        public decimal TakeawaySales { get; set; }

        public decimal DeliveryInvoices { get; set; }

        public decimal DeliverySales { get; set; }

        public decimal NewCustomers { get; set; } 
    }
}
