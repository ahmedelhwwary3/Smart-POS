using RepositoryLayer.Repositories.QuickAccessGroups;

namespace ServiceLayer.QuickAccessGroups;

public class QuickAccessGroupService : IQuickAccessGroupService
{
    private readonly IQuickAccessGroupRepository _repo;

    public QuickAccessGroupService(IQuickAccessGroupRepository repo)
    {
        _repo = repo;
    }
}
