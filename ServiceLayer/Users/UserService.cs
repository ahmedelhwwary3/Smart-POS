 
using RepositoryLayer.Repositories.Users;
using RepositoryLayer.Repositories.UserPreferences.Enums;
using RepositoryLayer.Repositories.Users.Enums;
using RepositoryLayer.Repositories.Authentication.DTOs;
using RepositoryLayer.Repositories.Authentication.Enums;
using RepositoryLayer.Repositories.Authentication.Results;
using RepositoryLayer.Repositories.Users.DTOs;

namespace ServiceLayer.Users;

public class UserService : IUserService
{
    private readonly IUserRepository _repo;

    public UserService(IUserRepository repo)
    {
        _repo = repo;
    }

    public async Task<LoginResult> LoginAsync(LoginRequest request)
    {
        //1.Check valid request
        var userSessionDTO = await _repo.GetUserSessionByUserNameAsync(request.UserName);
        if (userSessionDTO == null)
            return new LoginResult(enLoginStatus.InvalidCredentials);

        if (userSessionDTO.Status == enUserStatus.Inactive)
            return new LoginResult(enLoginStatus.Inactive);

        bool isValidPassword = BCrypt.Net.BCrypt
            .Verify(request.Password,userSessionDTO.PasswordHash);

        if(!isValidPassword)
            return new LoginResult(enLoginStatus.InvalidCredentials);

        //2.Prepare UI DTO - No Password
        var loginUserDTO = new LoginUserDTO
        {
            CashSession = userSessionDTO.CashSession,
            Id = userSessionDTO.Id,
            Language = userSessionDTO.Language,
            Permissions = userSessionDTO.Permissions,
            Role = userSessionDTO.Role,
            Status = userSessionDTO.Status,
            Theme = userSessionDTO.Theme,
            UserName = userSessionDTO.UserName
        };

        return new LoginResult(enLoginStatus.Succeeded, loginUserDTO);
    }

    public async Task<bool> HasOpenShiftAsync(int Id)
    {
        return await _repo.HasOpenShiftAsync(Id);
    }
}
