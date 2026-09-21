using RepositoryLayer.Repositories.Invoices.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.InvoiceNumberCounters
{
    public interface IInvoiceNumberCounterService
    {
        Task<GetInvoiceCountsResponse> GetCountAsync(int invoiceId);
    }
}
