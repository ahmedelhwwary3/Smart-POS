using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.Categories.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Categories
{
    public interface ICategoryRepository:IRepository<Category>
    {
        Task<List<CategoryLookUpResponse>> GetAllCategoryLookUpItemsAsync();
        Task<SearchCategoriesResponse> SearchCategoriesAsync(SearchCategoriesRequest request);
        Task<GetCategoryTopProductsResponse?> GetTopProductsByIdAsync(GetTopProductsRequest request);
        Task<Category?> GetAllVariantsAsync(int Id);
    }
}
