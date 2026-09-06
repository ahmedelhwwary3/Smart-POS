using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Entities; 
using RepositoryLayer.Repositories.UserQuickAccessVariants.DTOs;
using RepositoryLayer.Repositories.Users.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using RepositoryLayer.Enums;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.UserQuickAccessVariants
{
    public class UserQuickAccessVariantRepository : Repository<UserQuickAccessVariant>, IUserQuickAccessVariantRepository
    {

        public UserQuickAccessVariantRepository(SmartPOSDbContext context) : base(context) { }

        public async Task  DeleteByVariantIdAndUserIdAsync(DeleteUserQuickAccessVariantRequest request)
        {
            var quickAccessVariant = await Context.UserQuickAccessVariants
                .Where(i => i.UserId == request.UserId && i.VariantId == request.VariantId)
                .SingleOrDefaultAsync();
            if (quickAccessVariant != null)
            {
                Context.UserQuickAccessVariants.Remove(quickAccessVariant); 
            }
        }

        public async Task<List<QuickAccessProductVariantsResponse>>
            GetQuickAccessVariantsByUserIdAsync(int userId)
        {  
            return await Context.UserQuickAccessVariants
                .AsNoTracking()
                .Where(i => i.UserId == userId && i.Variant.Status==enRecordStatus.Active )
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
