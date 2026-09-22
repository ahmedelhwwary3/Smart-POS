using RepositoryLayer.Repositories.ProductVariants;
using RepositoryLayer.Repositories.ProductVariants.DTOs;

namespace ServiceLayer.ProductVariants;

public class ProductVariantService : IProductVariantService
{
    private readonly IProductVariantRepository _repo;

    public ProductVariantService(IProductVariantRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<ProductVariantResponse>> SearchByNameAsync(SearchProductVariantRequest request)
    {
        return await _repo.GetByVariantNameOrBarcodeAsync(request);
    }

    public async Task<List<ProductVariantResponse>> GetVariantsByCategoryNameAsync(GetProductVariantByCategoryNameRequest request)
    {
        return await _repo.GetProductVariantsByCategoryName(request);
    }

    public async Task<ProductVariantResponse?> GetByBarcodeAsync(SearchProductVariantRequest request)
    {
        return await _repo.GetByBarcodeAsync(request);
    }
}
