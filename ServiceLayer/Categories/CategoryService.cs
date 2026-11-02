using RepositoryLayer.Repositories.Categories;
using RepositoryLayer.Repositories.Categories.DTOs;
using RepositoryLayer.Enums;

namespace ServiceLayer.Categories;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;

    public CategoryService(ICategoryRepository repo)
    {
        _repo = repo;
    }

    public async Task<bool> ChangeActivationStatusByIdAsync(int Id)
    {
        var category = await _repo.FindAsync(Id);
        if (category == null)
            return false;

        category.Status = category.Status == enRecordStatus.Active ?
            enRecordStatus.Inactive : enRecordStatus.Active;
        int affectedRows = await _repo.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteByIdAsync(int Id)
    {
        var category = await _repo.FindAsync(Id);
        if (category == null)
            return false;

        category.Status = enRecordStatus.Deleted;
        int affectedRows = await _repo.SaveChangesAsync();
        return true;
    }

    public async Task<List<CategoryLookUpResponse>> GetAllCategoryLookUpItemsAsync()
    {
        return await _repo.GetAllCategoryLookUpItemsAsync();
    }

    public async Task<GetCategoryTopProductsResponse?> GetTopProductsByIdAsync(GetTopProductsRequest request)
    {
        return await _repo.GetTopProductsByIdAsync(request);
    }

    public async Task<SearchCategoriesResponse> SearchCategoriesAsync(SearchCategoriesRequest request)
    {
        return await _repo.SearchCategoriesAsync(request);
    }
}
