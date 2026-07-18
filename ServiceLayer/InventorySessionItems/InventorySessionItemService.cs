using RepositoryLayer.Repositories.InventorySessionItems;

namespace ServiceLayer.InventorySessionItems;

public class InventorySessionItemService : IInventorySessionItemService
{
    private readonly IInventorySessionItemRepository _repo;

    public InventorySessionItemService(IInventorySessionItemRepository repo)
    {
        _repo = repo;
    }
}
