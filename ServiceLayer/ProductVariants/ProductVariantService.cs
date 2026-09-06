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

    public async Task<List<ProductVariantResponse>> GetProductVariantsByCategoryNameAsync(GetProductVariantRequest request)
    {
        return await _repo.GetProductVariantsByCategoryName(request);
    }
}
