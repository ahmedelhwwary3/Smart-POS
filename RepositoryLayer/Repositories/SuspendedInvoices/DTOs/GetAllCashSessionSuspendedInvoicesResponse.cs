using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.SuspendedInvoices.DTOs
{
    public class GetAllCashSessionSuspendedInvoicesResponse
    {
        public int SuspendedInvoiceId { get; set; }
        public string? CustomerName { get; set; }
        public int ItemCount { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
