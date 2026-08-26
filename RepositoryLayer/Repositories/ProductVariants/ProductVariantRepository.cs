using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Entities;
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

        public ProductVariantRepository(SmartPOSDbContext context) : base(context)
        {

        }

        public async Task<List<ProductVariantResponse>> GetProductVariantsByCategoryName(string name)
        {
            return await Context.ProductVariants
                .Where(v => v.Product.Category.Name == name)
                .Select(v => new ProductVariantResponse
                { 
                    ProductName = v.Product.Name,
                    VariantId = v.VariantId,
                    VariantName = v.Name,
                    Price = v.SellingPrice,
                    VariantQuantity = v.Quantity
                }).ToListAsync(); 
        }
    }
}
