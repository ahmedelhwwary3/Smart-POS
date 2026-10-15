using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.SuspendedInvoiceItems
{
    public class SuspendedInvoiceItemRepository:Repository<SuspendedInvoiceItem>,ISuspendedInvoiceItemRepository
    {
         
        public SuspendedInvoiceItemRepository(SmartPOSDbContext context):base(context)
        {
            
        }

        public async Task<List<int>> GetSuspendedInvoiceItemIDsAsync(int suspendedInvoiceId)
        {
            return await Context.SuspendedInvoiceItems
                .Where(i => i.SuspendedInvoiceId == suspendedInvoiceId)
                .Select(i => i.ItemId)
                .ToListAsync();
        }
    }
}
