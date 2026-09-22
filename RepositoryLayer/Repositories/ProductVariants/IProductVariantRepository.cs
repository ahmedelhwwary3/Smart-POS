using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.ProductVariants.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.ProductVariants
{
    public interface IProductVariantRepository:IRepository<ProductVariant>
    {
        Task<List<ProductVariantResponse>> GetProductVariantsByCategoryName(GetProductVariantByCategoryNameRequest request);
        Task<decimal> GetCostPriceByIdAsync(int variantId);
        Task<List<ProductVariantResponse>> GetByVariantNameOrBarcodeAsync(SearchProductVariantRequest request);
        Task<ProductVariantResponse?> GetByBarcodeAsync(SearchProductVariantRequest request);
    }
}
