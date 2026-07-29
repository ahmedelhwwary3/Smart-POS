 
using RepositoryLayer.Enums;
using RepositoryLayer.Repositories.Authentication.DTOs;
using RepositoryLayer.Repositories.Authentication.Enums;
using RepositoryLayer.Repositories.Authentication.Results;
using RepositoryLayer.Repositories.UserPreferences.Enums;
using RepositoryLayer.Repositories.Users;
using RepositoryLayer.Repositories.Users.DTOs;
using RepositoryLayer.Repositories.Users.Enums;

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
        var loginSessionsDTO = await _repo.GetLoginSessionsByUserNameAsync(request.UserName);
        if (loginSessionsDTO == null)
            return new LoginResult(enLoginStatus.InvalidCredentials);

        var userSessionDTO = loginSessionsDTO.UserSession;
        if (userSessionDTO == null)
            return new LoginResult(enLoginStatus.InvalidCredentials);
         
        if (userSessionDTO.Status == enRecordStatus.Inactive)
            return new LoginResult(enLoginStatus.Inactive);

        bool isValidPassword = BCrypt.Net.BCrypt
            .Verify(request.Password,userSessionDTO.PasswordHash);

        if(!isValidPassword)
            return new LoginResult(enLoginStatus.InvalidCredentials);

        if(userSessionDTO.PasswordExpirationDays.HasValue)
        {
            DateTime expirationDate = userSessionDTO.PasswordChangedAt
                .AddDays(userSessionDTO.PasswordExpirationDays.Value);
            bool isPasswordExpired = DateTime.UtcNow >= expirationDate;
            if (isPasswordExpired)
                return new LoginResult(enLoginStatus.PasswordExpired);
        }
         
        //2.Prepare UI DTO - No Password
        var loginUserDTO = new LoginUserResponse
        { 
            Id = userSessionDTO.Id,
            Language = userSessionDTO.Language,
            Permissions = userSessionDTO.Permissions,
            Role = userSessionDTO.Role,
            Status = userSessionDTO.Status,
            Theme = userSessionDTO.Theme,
            UserName = userSessionDTO.UserName
        };

        return new LoginResult(
            enLoginStatus.Succeeded, 
            loginUserDTO,
            loginSessionsDTO.CashSession);
    }

    public async Task<bool> HasOpenShiftAsync(int Id)
    {
        return await _repo.HasOpenShiftAsync(Id);
    }

    public async Task<enChangePasswordStatus> ChangePasswordAsync(ChangePasswordRequest request)
    {
        if (request.CurrentPassword.Length < 8 || request.NewPassword.Length == 8 ||
            request.CurrentPassword.Length > 20 || request.NewPassword.Length > 20)
            return enChangePasswordStatus.InvalidLength;

        var user = await _repo.FindAsync(request.Id);

        if (user == null)
            return enChangePasswordStatus.UserNotFound;

        bool isNotChanged = BCrypt.Net.BCrypt
            .Verify(request.NewPassword, user.PasswordHash);
        if (isNotChanged)
            return enChangePasswordStatus.PasswordNotChanged;

        user.PasswordChangedAt = DateTime.UtcNow;
        user.PasswordHash = BCrypt.Net.BCrypt
            .HashPassword(request.NewPassword);

        int affectedRows = await _repo.SaveChangesAsync();
        return enChangePasswordStatus.Succeeded;
    }
}
