using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.SuspendedInvoices.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.SuspendedInvoices
{
    public class SuspendedInvoiceRepository : Repository<SuspendedInvoice>, ISuspendedInvoiceRepository
    {
        public SuspendedInvoiceRepository(SmartPOSDbContext context) : base(context)
        {

        }

       
    }
}
