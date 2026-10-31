using Azure.Core;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Entities;
using RepositoryLayer.Enums;
using RepositoryLayer.Repositories.ProductVariants.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.ProductVariants
{
    public class ProductVariantRepository : Repository<ProductVariant>, IProductVariantRepository
    {

        public ProductVariantRepository(SmartPOSDbContext context) : base(context) { }

        public async Task<List<ProductVariantResponse>> GetProductVariantsByCategoryName(GetProductVariantByCategoryNameRequest request)
        {
            return await Context.ProductVariants
                .AsNoTracking()
                .Where(v => v.Product.Category.Name == request.CategoryName && v.Status == enRecordStatus.Active)
                .OrderBy(v => v.Name)
                .Select(v => new ProductVariantResponse
                {
                    ProductName = v.Product.Name,
                    VariantId = v.VariantId,
                    VariantName = v.Name, 
                    Price = v.SellingPrice,
                    VariantStockQuantity = v.Quantity,
                    IsUserQuickAccessVariant = v.QuickAccessVariants.Any(v => v.UserId == request.UserId)
                }).ToListAsync();
        }

        public Task<decimal> GetCostPriceByIdAsync(int variantId)
        {
            return Context.ProductVariants
                .AsNoTracking()
                .Where(v => v.VariantId == variantId && v.Status == enRecordStatus.Active)
                .Select(v => v.CostPrice)
                .FirstOrDefaultAsync();
        }

        public async Task<List<ProductVariantResponse>> SearchByNameAsync(SearchProductVariantRequest request)
        {
            return await Context.ProductVariants
                .Where(v => v.Status == enRecordStatus.Active &&
                (v.Product.Name.Contains(request.Search) || v.Name.Contains(request.Search)))
               .Select(v => new ProductVariantResponse
               {
                   ProductName = v.Product.Name,
                   VariantId = v.VariantId,
                   VariantName = v.Name,
                   Price = v.SellingPrice,
                   VariantStockQuantity = v.Quantity,
                   IsUserQuickAccessVariant = v.QuickAccessVariants.Any(v => v.UserId == request.UserId)
               })
                .ToListAsync();
        }

        public async Task<ProductVariantResponse?> GetByBarcodeAsync(SearchProductVariantRequest request)
        {
            return await Context.ProductVariants
                  .Where(v => v.Barcode == request.Search && v.Status == enRecordStatus.Active)
                  .Select(v => new ProductVariantResponse
                  {
                      ProductName = v.Product.Name,
                      VariantId = v.VariantId,
                      VariantName = v.Name,
                      Price = v.SellingPrice,
                      VariantStockQuantity = v.Quantity,
                      IsUserQuickAccessVariant = v.QuickAccessVariants.Any(q => q.UserId == request.UserId)
                  }).SingleOrDefaultAsync();
        }
    }
}
