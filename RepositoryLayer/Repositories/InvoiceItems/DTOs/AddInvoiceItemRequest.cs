using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.InvoiceItems.DTOs
{
    public class AddInvoiceItemRequest
    { 
        public int VariantId { get; set; } 
        public string ProductNameSnapshot { get; set; } = null!; 
        public string VariantNameSnapshot { get; set; } = null!;   
        public decimal SelectedQuantity { get; set; } 
        public decimal UnitPrice { get; set; }
        //public decimal LineTotal { get; set; } 
    }
}
