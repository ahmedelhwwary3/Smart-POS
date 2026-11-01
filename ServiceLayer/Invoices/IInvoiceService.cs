using RepositoryLayer.Repositories.Invoices.DTOs;

namespace ServiceLayer.Invoices;

public interface IInvoiceService
{
     Task<GetDashboardResponse> GetDashboardAsync(int cashSessionId);
     Task<bool> AddAsync(AddInvoiceRequest request); 
    Task<GetSessionInvoiceResponse?> GetSessionInvoiceAsync(GetSessionInvoiceRequest request);

    /// <summary>
    /// Null means Session is new 
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<GetInvoiceCountsResponse?> GetCountAsync(GetInvoiceNumberCountRequest request);
    Task<GetSessionInvoiceResponse?> GetSessionInvoiceByNumberAsync(GetSessionInvoiceByNumberRequest request);
}
