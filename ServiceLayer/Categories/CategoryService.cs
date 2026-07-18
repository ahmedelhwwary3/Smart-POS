using RepositoryLayer.Repositories.Categories;

namespace ServiceLayer.Categories;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;

    public CategoryService(ICategoryRepository repo)
    {
        _repo = repo;
    }
}
