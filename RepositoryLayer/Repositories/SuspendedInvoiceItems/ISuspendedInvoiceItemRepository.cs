using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.SuspendedInvoiceItems
{
    public interface ISuspendedInvoiceItemRepository:IRepository<SuspendedInvoiceItem>
    {
        Task<List<int>> GetSuspendedInvoiceItemIDsAsync(int suspendedInvoiceId);
    }
}
