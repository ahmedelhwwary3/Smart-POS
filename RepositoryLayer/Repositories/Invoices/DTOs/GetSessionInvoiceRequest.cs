using RepositoryLayer.Repositories.Invoices.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class GetSessionInvoiceRequest
    {
        public long? InvoiceId { get; set; } = null;
        public int SessionId { get; set; }
        public enSessionInvoiceStatus Status { get; set; } = enSessionInvoiceStatus.Last;
    }
}
