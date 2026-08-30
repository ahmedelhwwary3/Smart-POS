using RepositoryLayer.Repositories.UserQuickAccessItems;
using RepositoryLayer.Repositories.UserQuickAccessVariants;
using RepositoryLayer.Repositories.UserQuickAccessVariants.DTOs; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.UserQuickAccessVariants
{
    public class UserQuickAccessVariantService: IUserQuickAccesVariantService
    {
        private readonly IUserQuickAccessVariantRepository _repo;
        public UserQuickAccessVariantService(IUserQuickAccessVariantRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<QuickAccessProductVariantsResponse>> GetQuickAccessVariantsByUserIdAsync(int userId)
        {
            return await _repo.GetQuickAccessVariantsByUserIdAsync(userId);
        }
    }
}
