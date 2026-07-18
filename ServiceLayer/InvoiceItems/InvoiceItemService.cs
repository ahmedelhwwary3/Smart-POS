using RepositoryLayer.Repositories.InvoiceItems;

namespace ServiceLayer.InvoiceItems;

public class InvoiceItemService : IInvoiceItemService
{
    private readonly IInvoiceItemRepository _repo;

    public InvoiceItemService(IInvoiceItemRepository repo)
    {
        _repo = repo;
    }
}
