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
                .Where(c=>c.Status!=enRecordStatus.Inactive) // !Deleted is global filter
                .Select(c => new CategoryLookUpResponse
                { 
                    Name = c.Name
                }
                ).ToListAsync();
        }
    }
}