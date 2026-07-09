using RepositoryLayer._Entities;
using RepositoryLayer.AuditLogs;
using RepositoryLayer.Entities;
using RepositoryLayer.Invoices.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Invoices
{
    public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
    {

        public InvoiceRepository(SmartPOSDbContext context) : base(context) { }

        public Task<GetDashboardDTO> GetDashboardAsync()
        {
            throw new NotImplementedException();
        }
    }
}
