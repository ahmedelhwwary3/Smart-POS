 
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
        var user = await _repo.GetUserSessionByUserNameAsync(request.UserName);
        if (user == null)
            return new LoginResult(enLoginStatus.InvalidCredentials);

        if (user.Status == enUserStatus.Inactive)
            return new LoginResult(enLoginStatus.Inactive);

        bool isValidPassword = BCrypt.Net.BCrypt
            .Verify(request.Password,user.PasswordHash);

        if(!isValidPassword)
            return new LoginResult(enLoginStatus.InvalidCredentials);

        //2.Prepare userSession object
        var userSessionDTO = new UserSessionDTO()
        {
            Id=user.Id,
            Permissions=user.Permissions,
            Role=user.Role,
            Status=user.Status,
            UserName=user.UserName,
            Language=user.UserPreferences?.Language??enLanguage.English_en,
            Theme=user.UserPreferences?.Theme??enTheme.Light
        };
        return new LoginResult(enLoginStatus.Succeeded,userSessionDTO);
    }

    public async Task<bool> HasOpenShiftAsync(int Id)
    {
        return await _repo.HasOpenShiftAsync(Id);
    }
}
