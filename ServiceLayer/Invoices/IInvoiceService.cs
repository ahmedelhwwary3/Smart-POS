using RepositoryLayer.Repositories.Invoices.DTOs;

namespace ServiceLayer.Invoices;

public interface IInvoiceService
{
     Task<GetDashboardDTO> GetDashboardAsync(int cashSessionId);
}
