using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using RepositoryLayer.Repositories.Users.DTOs;


namespace RepositoryLayer.Repositories.Users
{
    public interface IUserRepository:IRepository<User>
    {
        Task<LoginSessionsResponse?> GetLoginSessionsByUserNameAsync(string userName);
        Task<bool> HasOpenShiftAsync(int Id);
        Task<string?> GetPasswordAsync(int Id); 
        
    }
}
