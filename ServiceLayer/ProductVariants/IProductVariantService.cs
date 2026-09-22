using RepositoryLayer.Repositories.ProductVariants.DTOs;

namespace ServiceLayer.ProductVariants;

public interface IProductVariantService
{
    Task<List<ProductVariantResponse>> GetVariantsByCategoryNameAsync(GetProductVariantByCategoryNameRequest request);
    Task<List<ProductVariantResponse>> SearchByNameAsync(SearchProductVariantRequest request);
    Task<ProductVariantResponse?> GetByBarcodeAsync(SearchProductVariantRequest request);
}
