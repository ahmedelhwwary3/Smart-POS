using RepositoryLayer.Repositories.Categories.DTOs;

namespace ServiceLayer.Categories;

public interface ICategoryService
{
    Task<List<CategoryLookUpResponse>> GetAllCategoryLookUpItemsAsync();
    Task<SearchCategoriesResponse> SearchCategoriesAsync(SearchCategoriesRequest request);
    /// <summary>
    /// False means not found
    /// </summary>
    /// <param name="Id"></param>
    /// <returns></returns>
    Task<bool> ChangeActivationStatusByIdAsync(int Id);
    Task<bool> DeleteByIdAsync(int Id);
    Task<GetCategoryTopProductsResponse?> GetTopProductsByIdAsync(GetTopProductsRequest request);
}
