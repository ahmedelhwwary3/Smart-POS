using RepositoryLayer.Repositories.QuickAccessItems;

namespace ServiceLayer.QuickAccessItems;

public class QuickAccessItemService : IQuickAccessItemService
{
    private readonly IQuickAccessItemRepository _repo;

    public QuickAccessItemService(IQuickAccessItemRepository repo)
    {
        _repo = repo;
    }
}
