using RepositoryLayer.Repositories.Invoices.DTOs;
using RepositoryLayer.Repositories.SuspendedInvoices.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.SuspendedInvoices
{
    public interface ISuspendedInvoiceService
    {
        Task AddAsync(AddSuspendedInvoiceRequest request);
        Task<int> GetCountByCashSessionIdAsync(int sessionId);
        Task<List<GetAllCashSessionSuspendedInvoicesResponse>> GetAllCashSessionSuspendedInvoicesAsync(int sessionId);
        Task<GetCashSessionSuspendedInvoiceResponse?> GetCashSessionSuspendedInvoiceAsync(int suspendedInvoiceId);
        Task<GetSessionInvoiceResponse?> CompleteSuspendedInvoiceBySuspendedIdAsync(int suspendedInvoiceId);
    }
}
