using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class DashboardLowStockAlertItem
    {
        public int ProductId { get; set; }

        public string VariantName { get; set; }  

        public string? Barcode { get; set; }  

        public string ProductName { get; set; } 

        public decimal CurrentQuantity { get; set; }

        public decimal MinimumQuantity { get; set; }
    }
}
