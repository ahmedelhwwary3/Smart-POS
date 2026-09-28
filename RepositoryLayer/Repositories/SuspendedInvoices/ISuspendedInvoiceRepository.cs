using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.Invoices.DTOs;
using RepositoryLayer.Repositories.SuspendedInvoices.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.SuspendedInvoices
{
    public interface ISuspendedInvoiceRepository:IRepository<SuspendedInvoice>
    {
        Task<int> GetCountByCashSessionIdAsync(int sessionId);
        Task<List<GetAllCashSessionSuspendedInvoicesResponse>> GetAllCashSessionSuspendedInvoicesAsync(int sessionId);
        Task<GetCashSessionSuspendedInvoiceResponse?> GetCashSessionSuspendedInvoiceAsync(long suspendedInvoiceId);
        Task<GetSessionInvoiceResponse?> GetInvoiceBySuspendedInvoiceIdAsync(long suspendedInvoiceId);
    }
}
