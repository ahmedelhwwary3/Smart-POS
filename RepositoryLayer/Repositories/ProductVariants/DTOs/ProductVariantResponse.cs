using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.ProductVariants.DTOs
{
    public class ProductVariantResponse
    { 
        public int VariantId { get; set; } 
        public string VariantName { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public decimal VariantStockQuantity  { get; set; } 
        public bool IsUserQuickAccessVariant { get; set; }
     
    }
}
