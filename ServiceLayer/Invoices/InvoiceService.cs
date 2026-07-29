 
using RepositoryLayer.Repositories.Invoices;
using RepositoryLayer.Repositories.Invoices.DTOs;

namespace ServiceLayer.Invoices;

public class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _repo;

    public InvoiceService(IInvoiceRepository repo)
    {
        _repo = repo;
    }

    public async Task<GetDashboardResponse> GetDashboardAsync(int cashSessionId)
    { 
        return await _repo.GetDashboardAsync(cashSessionId);
    }
}
