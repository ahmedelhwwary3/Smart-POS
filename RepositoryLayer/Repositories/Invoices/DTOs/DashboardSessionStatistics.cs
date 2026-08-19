using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class DashboardSessionStatistics
    { 

        public decimal Returns { get; set; }
        public decimal ReturnsChangePercentage { get; set; }

        public decimal Sales { get; set; }
        public decimal SalesChangePercentage { get; set; }

        public decimal Invoices { get; set; }
        public decimal InvoicesChangePercentage { get; set; }

        public decimal Profits { get; set; }
        public decimal ProfitsChangePercentage { get; set; }

        public decimal Customers { get; set; }
        public decimal CustomersChangePercentage { get; set; }
    }
}
