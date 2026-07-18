using RepositoryLayer.Repositories.Authentication.DTOs;
using RepositoryLayer.Repositories.Authentication.Results;

namespace ServiceLayer.Users;

public interface IUserService
{
    Task<LoginResult> LoginAsync(LoginRequest request);
    Task<bool> HasOpenShiftAsync(int Id);
}
