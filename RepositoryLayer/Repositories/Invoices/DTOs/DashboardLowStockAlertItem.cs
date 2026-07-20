using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class DashboardLowStockAlertItem
    {
        public int VariantId { get; set; }

        public string VariantName { get; set; }  

        public string? Barcode { get; set; }  

        public string ProductName { get; set; } 

        public decimal Quantity { get; set; }

        public decimal MinimumQuantity { get; set; }
    }
}
