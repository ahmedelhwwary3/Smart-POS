using RepositoryLayer.Invoices;
using RepositoryLayer.Invoices.DTOs;
using RepositoryLayer.Invoices.Enums;

namespace ServiceLayer.Invoices;

public class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _repo;

    public InvoiceService(IInvoiceRepository repo)
    {
        _repo = repo;
    }

    public async Task<GetDashboardDTO> GetDashboardAsync()
    { 
        return await _repo.GetDashboardAsync();
    }
}
