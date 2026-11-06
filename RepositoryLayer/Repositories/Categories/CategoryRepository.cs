using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.Categories.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RepositoryLayer.Enums;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Categories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(SmartPOSDbContext context) : base(context)
        {

        }



        public async Task<List<CategoryLookUpResponse>> GetAllCategoryLookUpItemsAsync()
        {
            return await Context.Categories
                .AsNoTracking()
                .Where(c => c.Status == enRecordStatus.Active)
                .OrderBy(c => c.Name)
                .Select(c => new CategoryLookUpResponse
                {
                    Name = c.Name
                }).ToListAsync();
        }

        public async Task<Category?> GetAllVariantsAsync(int Id)
        {
            return await Context.Categories
                .Include(c => c.Products)
                .ThenInclude(p => p.ProductVariants)
                .SingleOrDefaultAsync(c => c.CategoryId == Id);
        }

        public async Task<GetCategoryTopProductsResponse?> GetTopProductsByIdAsync(GetTopProductsRequest request)
        {
            var result = Context.Categories
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(c => c.CategoryId == request.CategoryId)
                .Select(c => new GetCategoryTopProductsResponse
                {
                    CategoryName = c.Name,
                    Status = c.Status,
                    TotalCount=Context.ProductVariants
                    .Where(ct=>ct.Product.CategoryId==request.CategoryId)
                    .Count(),

                    TopProducts = c.Products
                        .SelectMany(p => p.ProductVariants)
                        .OrderByDescending(v => v.SellingPrice - v.CostPrice)
                        .ThenByDescending(v => v.SellingPrice)
                        .Take(request.TopCount)
                        .Select(v => new CategoryTopProductResponse
                        {
                            VariantId = v.VariantId,
                            ProductId = v.ProductId,
                            Name =$"{v.Product.Name} ({v.Name})" ,
                            SellingPrice = v.SellingPrice,
                            Profit = v.Profit,
                            Quantity = v.Quantity,
                            Status = v.Status
                        })
                        .ToList()
                });

            return await result.FirstOrDefaultAsync();
        }

        public async Task<SearchCategoriesResponse> SearchCategoriesAsync(SearchCategoriesRequest request)
        {
            enRecordStatus? status = request.Status switch
            {
                enRecordStatusFilter.Active => enRecordStatus.Active,
                enRecordStatusFilter.Inactive => enRecordStatus.Inactive,
                enRecordStatusFilter.Deleted => enRecordStatus.Deleted,
                _ => null
            };

            var query = Context.Categories
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(c =>
                (status == null || c.Status == status)
                &&
                (string.IsNullOrEmpty(request.Name) || c.Name.Contains(request.Name)
                ));

            var result = await query
                .Select(c => new SearchCategoriesResponse
            {
                Count = query.Count(),
                Categories =
                 query.Select(c => new CategoryResponse
                 {
                     Name = c.Name,
                     Status = c.Status,
                     Id = c.CategoryId,
                     Products = c.Products
                     .SelectMany(p=>p.ProductVariants)
                     .Count()
                 }).ToList()
            }
            ).FirstOrDefaultAsync();

            return result ?? new SearchCategoriesResponse()
            {
                Categories = new List<CategoryResponse>(),
                Count = 0
            };
        }
    }
}