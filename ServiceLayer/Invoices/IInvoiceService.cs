using RepositoryLayer.Invoices.DTOs;

namespace ServiceLayer.Invoices;

public interface IInvoiceService
{
     Task<GetDashboardDTO> GetDashboardAsync();
}
