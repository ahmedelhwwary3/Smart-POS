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
            return await Context.InvoiceNumberCounters
                .Where(c => c.CounterDate == today)
                .OrderByDescending(c=>c.Id)
                .Select(c => c.LastNumber)
                .FirstOrDefaultAsync(); //default 0 
        }
    }
}
