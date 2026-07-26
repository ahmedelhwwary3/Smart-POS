using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.Users.DTOs;


namespace RepositoryLayer.Repositories.Users
{
    public interface IUserRepository:IRepository<User>
    {
        Task<LoginSessionsDTO?> GetLoginSessionsByUserNameAsync(string userName);
        Task<bool> HasOpenShiftAsync(int Id);
    }
}
