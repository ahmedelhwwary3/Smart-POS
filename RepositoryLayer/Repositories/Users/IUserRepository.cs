using RepositoryLayer.Entities;
 

namespace RepositoryLayer.Repositories.Users
{
    public interface IUserRepository:IRepository<User>
    {
        Task<User?> GetUserSessionByUserNameAsync(string userName);
        Task<bool> HasOpenShiftAsync(int Id);
    }
}
