using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.Invoices.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices
{
    public interface IInvoiceRepository:IRepository<Invoice>
    {
        Task<GetDashboardResponse> GetDashboardAsync(int cashSessionId);
        Task<GetSessionInvoiceResponse?> GetSessionInvoiceAsync(GetSessionInvoiceRequest request);
        Task<GetInvoiceCountsResponse?> GetNumberCountAsync(GetInvoiceNumberCountRequest request);  
        Task<GetSessionInvoiceResponse?> GetSessionInvoiceByNumberAsync(GetSessionInvoiceByNumberRequest request); 
    }
}
