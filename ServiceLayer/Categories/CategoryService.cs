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

    protected enRecordStatus GetInversedStatus(enRecordStatus oldStatus) 
        => oldStatus == enRecordStatus.Active ? enRecordStatus.Inactive : enRecordStatus.Active;

    public async Task<bool> ChangeActivationStatusByIdAsync(int Id)
    {
        var category = await _repo.GetAllVariantsAsync(Id);
        if (category == null)
            return false;

        enRecordStatus newStatus = GetInversedStatus(category.Status);
        _repo.ChangeAutoDetectChangesStatus(false);
        category.Status = newStatus;

        foreach (var prd in category.Products)
        {
            prd.Status = newStatus;
            foreach (var variant in prd.ProductVariants)
            {
                variant.Status = newStatus;
            }
        }
        _repo.ChangeAutoDetectChangesStatus(true);
        int affectedRows = await _repo.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteByIdAsync(int Id)
    {
        var category = await _repo.GetAllVariantsAsync(Id);
        if (category == null)
            return false;

        _repo.ChangeAutoDetectChangesStatus(false);
        category.Status = enRecordStatus.Deleted;
        foreach(var prd in category.Products)
        {
            prd.Status = enRecordStatus.Deleted;
            foreach (var variant in prd.ProductVariants)
            {
                variant.Status = enRecordStatus.Deleted;
            }
        }
        _repo.ChangeAutoDetectChangesStatus(true);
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
