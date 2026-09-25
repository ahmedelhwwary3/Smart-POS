using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.SuspendedInvoices.DTOs
{
    public class GetCashSessionSuspendedInvoiceResponse
    {
        public decimal TotalPrice   { get; set; }

        public string CustomerName { get; set; }

        public decimal SubTotal {  get; set; }

        public decimal? Discount { get; set; }

        public decimal? DeliveryFee{ get; set; }

        public DateTime SuspendedAt { get; set; }
        public List<CashSessionSuspendedInvoiceItem> Items { get; set; }
    }
}
