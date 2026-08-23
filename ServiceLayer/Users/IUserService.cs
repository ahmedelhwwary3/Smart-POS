using RepositoryLayer.Repositories.Authentication.DTOs;
using RepositoryLayer.Repositories.Authentication.Results;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using RepositoryLayer.Repositories.Users.DTOs;
using RepositoryLayer.Repositories.Users.Enums;

namespace ServiceLayer.Users;

public interface IUserService
{
    Task<LoginResult> LoginAsync(LoginRequest request);
    Task<bool> HasOpenShiftAsync(int Id);
    Task<enChangePasswordStatus> ChangePasswordAsync(ChangePasswordRequest request);
    
}
