using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Entities; 
using RepositoryLayer.Repositories.UserQuickAccessVariants.DTOs;
using RepositoryLayer.Repositories.Users.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.UserQuickAccessVariants
{
    public class UserQuickAccessVariantRepository : Repository<UserQuickAccessVariant>, IUserQuickAccessVariantRepository
    {

        public UserQuickAccessVariantRepository(SmartPOSDbContext context) : base(context) { }

        public async Task<List<QuickAccessProductVariantsResponse>>
            GetQuickAccessVariantsByUserIdAsync(int userId)
        {  
            return await Context.UserQuickAccessVariants
                .AsNoTracking()
                .Where(i => i.UserId == userId)
                .OrderBy(i=>i.Variant.Name)
                .Select(i=>new QuickAccessProductVariantsResponse
                {
                    ProductName = i.Variant.Product.Name,
                    VariantId = i.VariantId,
                    VariantName = i.Variant.Name,
                    Price = i.Variant.SellingPrice,
                    VariantQuantity = i.Variant.Quantity 
                }).ToListAsync();
        }
    }
}
