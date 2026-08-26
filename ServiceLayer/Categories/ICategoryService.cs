using RepositoryLayer.Repositories.Categories.DTOs;

namespace ServiceLayer.Categories;

public interface ICategoryService
{
    Task<List<CategoryLookUpResponse>> GetAllCategoryLookUpItemsAsync();
}
