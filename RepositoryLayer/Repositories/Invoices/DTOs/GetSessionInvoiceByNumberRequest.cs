using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class GetSessionInvoiceByNumberRequest
    {
        public int InvoiceNumber { get; set; }
        public int SessionId { get; set; }
    }
}
