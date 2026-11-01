using RepositoryLayer.Enums;
using RepositoryLayer.Repositories.Customers.DTOs;
using RepositoryLayer.Repositories.InvoiceItems.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class GetSessionInvoiceResponse
    {
        /// <summary>
        /// null if it was suspended to be completed
        /// </summary>
        public long? InvoiceId { get; set; }
        public int SessionId { get; set; }
        public int UserId { get; set; }

        public int InvoiceNumber { get; set; }

        public AddOrUpdateCustomerRequest? Customer { get; set; }

        /// <summary>
        /// null if it was suspended to be completed
        /// </summary>
        public enPaymentMethod? PaymentMethod { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? DeliveryFee { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
        public List<AddInvoiceItemRequest> InvoiceItems { get; set; } = new List<AddInvoiceItemRequest>();
    }
}
