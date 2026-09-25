using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.SuspendedInvoices.DTOs
{
    public class CashSessionSuspendedInvoiceItem
    {
        public long ItemId { get; set; }    
        public string ProductName { get; set; }  
        public string VariantName{ get; set; }   
        public decimal UnitPrice { get; set; } 
        public decimal Quantity { get; set; }
    }
}
