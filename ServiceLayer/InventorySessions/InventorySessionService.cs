using RepositoryLayer.Repositories.InventorySessions;

namespace ServiceLayer.InventorySessions;

public class InventorySessionService : IInventorySessionService
{
    private readonly IInventorySessionRepository _repo;

    public InventorySessionService(IInventorySessionRepository repo)
    {
        _repo = repo;
    }
}
