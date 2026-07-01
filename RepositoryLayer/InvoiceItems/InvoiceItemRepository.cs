using RepositoryLayer._Entities;
using RepositoryLayer.AuditLogs;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.InvoiceItems
{
    public class InvoiceItemRepository : Repository<InvoiceItem>, IInvoiceItemRepository
    {

        public InvoiceItemRepository(SmartPOSDbContext context) : base(context)
        {

        }


    }
}
