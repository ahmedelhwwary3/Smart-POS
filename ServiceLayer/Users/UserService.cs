
using RepositoryLayer.Enums;
using RepositoryLayer.Repositories.Authentication.DTOs;
using RepositoryLayer.Repositories.Authentication.Enums;
using RepositoryLayer.Repositories.Authentication.Results;
using RepositoryLayer.Repositories.UserPreferences.Enums;
using RepositoryLayer.Repositories.Users;
using RepositoryLayer.Repositories.Users.DTOs;
using RepositoryLayer.Repositories.Users.Enums;
using System.Text.RegularExpressions;
using RepositoryLayer.Helpers;
using RepositoryLayer.Entities;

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

        //2.Prepare UI DTO - No Password
        var loginUserResponse = new LoginUserResponse
        {
            Id = userSessionDTO.Id,
            Language = userSessionDTO.Language,
            Permissions = userSessionDTO.Permissions,
            Role = userSessionDTO.Role,
            Status = userSessionDTO.Status,
            Theme = userSessionDTO.Theme,
            UserName = userSessionDTO.UserName
        };

        if (userSessionDTO.PasswordExpirationDays.HasValue)
        {
            DateTime expirationDate = userSessionDTO.PasswordChangedAt
                .AddDays(userSessionDTO.PasswordExpirationDays.Value);
            bool isPasswordExpired = DateTime.UtcNow >= expirationDate;
            if (isPasswordExpired)
                return new LoginResult(enLoginStatus.PasswordExpired, loginUserResponse);
        }
           
        return new LoginResult(
            enLoginStatus.Succeeded, 
            loginUserResponse,
            loginSessionsDTO.CashSession);
    }

    public async Task<bool> HasOpenShiftAsync(int Id)
    {
        return await _repo.HasOpenShiftAsync(Id);
    }

    public async Task<enChangePasswordStatus> ChangePasswordAsync(ChangePasswordRequest request)
    {
        if (!Regex.IsMatch(request.NewPassword, FormatHelper.Password)||
            request.NewPassword.Length == 8 || request.NewPassword.Length > 20)
            return enChangePasswordStatus.InvalidPassword; 
        
        if (!request.NewPassword.Equals(request.ConfirmPassword))
            return enChangePasswordStatus.NotMatchedPasswords;

        var user = await _repo.FindAsync(request.Id);

        if (user == null)
            return enChangePasswordStatus.UserNotFound;

        bool isCorrect = BCrypt.Net.BCrypt
            .Verify(request.CurrentPassword,user.PasswordHash);
        if (!isCorrect)
            return enChangePasswordStatus.IncorrectCurrent;

        bool isChanged = !request.NewPassword
            .Equals(request.CurrentPassword);
        if (!isChanged)
            return enChangePasswordStatus.PasswordNotChanged;

        user.PasswordChangedAt = DateTime.UtcNow;
        user.PasswordHash = BCrypt.Net.BCrypt
            .HashPassword(request.NewPassword);

        int affectedRows = await _repo.SaveChangesAsync();
        return enChangePasswordStatus.Succeeded;
    }
}
