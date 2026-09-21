using RepositoryLayer.Repositories.InvoiceNumberCounters;
using RepositoryLayer.Repositories.Invoices.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.InvoiceNumberCounters
{
    public class InvoiceNumberCounterService:IInvoiceNumberCounterService
    {
        private readonly IInvoiceNumberCounterRepository _repo;
        public InvoiceNumberCounterService(IInvoiceNumberCounterRepository repo)
        {
            _repo = repo;
        }

        public Task<GetInvoiceCountsResponse> GetCountAsync(int invoiceId)
        {
            throw new NotImplementedException();
        }
    }
}
