using RepositoryLayer.Authentication.DTOs;
using RepositoryLayer.Authentication.Results;

namespace ServiceLayer.Users;

public interface IUserService
{
    Task<LoginResult> LoginAsync(LoginRequest request);
}
