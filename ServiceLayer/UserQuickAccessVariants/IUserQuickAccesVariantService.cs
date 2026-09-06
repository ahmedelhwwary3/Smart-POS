 
using RepositoryLayer.Repositories.UserQuickAccessVariants.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.UserQuickAccessVariants
{
    public interface IUserQuickAccesVariantService
    {
        Task<List<QuickAccessProductVariantsResponse>> GetQuickAccessVariantsByUserIdAsync(int userId);
        Task DeleteByVariantAndUserIdAsync(DeleteUserQuickAccessVariantRequest request);
        Task AddAsync(AddUserQuickAccessVariantRequest request);
    }
}
