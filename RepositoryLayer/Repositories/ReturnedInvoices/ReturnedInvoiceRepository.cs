using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.AuditLogs
{
    public class ReturnedInvoiceRepository : Repository<ReturnedInvoice>, IReturnedInvoiceRepository
    { 

        public ReturnedInvoiceRepository(SmartPOSDbContext context):base(context)
        {

        }


    }
}
