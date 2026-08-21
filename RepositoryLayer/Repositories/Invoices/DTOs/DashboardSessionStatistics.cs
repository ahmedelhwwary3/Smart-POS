using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class DashboardSessionStatistics
    { 

        public decimal TotalReturns { get; set; }
        public decimal ReturnsChangePercentage { get; set; }

        public decimal TotalSales { get; set; }
        public decimal SalesChangePercentage { get; set; }

        public decimal InvoicesCount { get; set; }
        public decimal InvoicesChangePercentage { get; set; }

        public decimal TotalProfits { get; set; }
        public decimal ProfitsChangePercentage { get; set; }

        public decimal CustomersCount { get; set; }
        public decimal CustomersChangePercentage { get; set; }
    }
}
