using RepositoryLayer.Repositories.UserQuickAccessItems;
using RepositoryLayer.Repositories.UserQuickAccessVariants;
using RepositoryLayer.Repositories.UserQuickAccessVariants.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using RepositoryLayer.Repositories.UserQuickAccessVariants;
using System.Text;
using System.Threading.Tasks;
using RepositoryLayer.Entities;

namespace ServiceLayer.UserQuickAccessVariants
{
    public class UserQuickAccessVariantService : IUserQuickAccesVariantService
    {
        private readonly IUserQuickAccessVariantRepository _repo;
        public UserQuickAccessVariantService(IUserQuickAccessVariantRepository repo)
        {
            _repo = repo;
        }

        public async Task AddAsync(AddUserQuickAccessVariantRequest request)
        {
            var quickAccessVariant = new UserQuickAccessVariant
            {
                UserId = request.UserId,
                VariantId = request.VariantId
            };
            await _repo.AddAsync(quickAccessVariant);
            int affectedRows = await _repo.SaveChangesAsync();
        }

        public async Task DeleteByVariantAndUserIdAsync(DeleteUserQuickAccessVariantRequest request)
        {
            await _repo.DeleteByVariantIdAndUserIdAsync(request);
            int affectedRows = await _repo.SaveChangesAsync();
        }

        public async Task<List<QuickAccessProductVariantsResponse>> GetQuickAccessVariantsByUserIdAsync(int userId)
        {
            return await _repo.GetQuickAccessVariantsByUserIdAsync(userId);
        }
    }
}
