using RepositoryLayer.Repositories.Customers.DTOs;
using RepositoryLayer.Repositories.InvoiceItems.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.SuspendedInvoices.DTOs
{
    public class AddSuspendedInvoiceRequest
    { 
        public int SessionId { get; set; }
        public int UserId { get; set; }
         
        public AddOrUpdateCustomerRequest Customer { get; set; }
        
        public decimal? DiscountAmount { get; set; } 
        public decimal? DeliveryFee { get; set; }  

        public List<AddInvoiceItemRequest>SuspendedInvoiceItems { get; set; }


    }
}
