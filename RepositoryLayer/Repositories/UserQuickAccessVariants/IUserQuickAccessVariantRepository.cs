using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.CashSessions.DTOs; 
using RepositoryLayer.Repositories.UserQuickAccessVariants.DTOs;
using RepositoryLayer.Repositories.Users.DTOs;


namespace RepositoryLayer.Repositories.UserQuickAccessVariants
{
    public interface IUserQuickAccessVariantRepository : IRepository<UserQuickAccessVariant>
    {
        Task<List<QuickAccessProductVariantsResponse>> GetQuickAccessVariantsByUserIdAsync(int userId);
        Task DeleteByVariantIdAndUserIdAsync(DeleteUserQuickAccessVariantRequest request);
    }
}
