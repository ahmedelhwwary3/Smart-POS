using RepositoryLayer.Repositories.ProductVariants;

namespace ServiceLayer.ProductVariants;

public class ProductVariantService : IProductVariantService
{
    private readonly IProductVariantRepository _repo;

    public ProductVariantService(IProductVariantRepository repo)
    {
        _repo = repo;
    }
}
