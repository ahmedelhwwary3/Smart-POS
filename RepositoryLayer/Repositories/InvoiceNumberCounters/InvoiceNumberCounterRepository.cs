using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.InvoiceNumberCounters
{
    public class InvoiceNumberCounterRepository:Repository<InvoiceNumberCounter>, IInvoiceNumberCounterRepository
    {
        public InvoiceNumberCounterRepository(SmartPOSDbContext context) : base(context)
        {
            
        }

        public async Task<int> GetLastInvoiceNumberAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            int? lastInvoiceNumber = await Context.InvoiceNumberCounters
                .Where(c => c.CounterDate == today)
                .Select(c => c.CounterValue)
                .SingleOrDefaultAsync();

            if (lastInvoiceNumber.HasValue)
                return lastInvoiceNumber.Value;
            return 0;
        }
    }
}
