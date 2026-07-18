using RepositoryLayer.Repositories.Products;

namespace ServiceLayer.Products;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }
}
