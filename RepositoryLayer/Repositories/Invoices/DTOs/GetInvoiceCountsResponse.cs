using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class GetInvoiceCountsResponse
    {
        public int Current { get; set; }
        public int Total { get; set; }
    }
}
