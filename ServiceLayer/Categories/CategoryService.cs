using RepositoryLayer.Repositories.Categories;
using RepositoryLayer.Repositories.Categories.DTOs;

namespace ServiceLayer.Categories;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;

    public CategoryService(ICategoryRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<CategoryLookUpResponse>> GetAllCategoryLookUpItemsAsync()
    {
        return await _repo.GetAllCategoryLookUpItemsAsync();
    }
}
