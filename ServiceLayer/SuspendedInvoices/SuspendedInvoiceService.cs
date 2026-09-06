using RepositoryLayer.Repositories.SuspendedInvoices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.SuspendedInvoices
{
    public class SuspendedInvoiceService:ISuspendedInvoiceService
    {
        private readonly ISuspendedInvoiceRepository _repo;
        public SuspendedInvoiceService(ISuspendedInvoiceRepository repo)
        {
            _repo= repo;
        }
    }
}
