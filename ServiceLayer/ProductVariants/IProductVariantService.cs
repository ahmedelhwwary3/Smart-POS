using RepositoryLayer.Repositories.ProductVariants.DTOs;

namespace ServiceLayer.ProductVariants;

public interface IProductVariantService
{
    Task<List<ProductVariantResponse>> GetProductVariantsByCategoryNameAsync(GetProductVariantRequest request);
}
