using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.ProductVariants.DTOs;
using System;
using RepositoryLayer.Enums;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.ProductVariants
{
    public class ProductVariantRepository : Repository<ProductVariant>, IProductVariantRepository
    {

        public ProductVariantRepository(SmartPOSDbContext context) : base(context) { }

        public async Task<List<ProductVariantResponse>> GetProductVariantsByCategoryName(GetProductVariantRequest request)
        {  
            return await Context.ProductVariants
                .AsNoTracking()
                .Where(v => v.Product.Category.Name == request.CategoryName && v.Status==enRecordStatus.Active)
                .OrderBy(v=>v.Name)
                .Select(v => new ProductVariantResponse
                { 
                    ProductName = v.Product.Name,
                    VariantId = v.VariantId,
                    VariantName = v.Name,
                    Price = v.SellingPrice,
                    VariantQuantity = v.Quantity,
                    IsUserQuickAccessVariant=v.QuickAccessVariants.Any(v=>v.UserId == request.UserId)
                }).ToListAsync(); 
        }

        public Task<decimal> GetCostPriceByIdAsync(int variantId)
        {
            return Context.ProductVariants
                .Where(v => v.VariantId == variantId && v.Status == enRecordStatus.Active)
                .Select(v => v.CostPrice)
                .FirstOrDefaultAsync();
        }
    }
}
