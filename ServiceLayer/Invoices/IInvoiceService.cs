using RepositoryLayer.Repositories.Invoices.DTOs;

namespace ServiceLayer.Invoices;

public interface IInvoiceService
{
     Task<GetDashboardResponse> GetDashboardAsync(int cashSessionId);
     Task<bool> AddAsync(AddInvoiceRequest request);
}
