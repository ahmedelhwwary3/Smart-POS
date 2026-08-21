using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using RepositoryLayer.Repositories.CashSessions.Enums;
using RepositoryLayer.Repositories.UserPreferences.Enums;
using RepositoryLayer.Repositories.Users.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Users
{
    public class UserRepository : Repository<User>, IUserRepository
    {

        public UserRepository(SmartPOSDbContext context) : base(context) { }

        public async Task<LoginSessionsResponse?> GetLoginSessionsByUserNameAsync(string userName)
        {
            var passwordExpirationQuery = Context.BusinessSettings
                    .Select(s => s.PasswordExpirationDays);

            var query = Context.Users
                .AsNoTracking()
                .Where(u => u.UserName == userName)
                .Select(
                (u => new LoginSessionsResponse()
                {
                    UserSession = new UserSessionResponse
                    {
                        UserName = u.UserName,
                        Id = u.Id,
                        Language = u.UserPreferences.Language,
                        Theme = u.UserPreferences.Theme,
                        Permissions = u.Permissions,
                        Role = u.Role,
                        Status = u.Status,
                        PasswordHash = u.PasswordHash,
                        PasswordChangedAt = u.PasswordChangedAt,
                        PasswordExpirationDays = passwordExpirationQuery.SingleOrDefault()
                    },

                    CashSession = Context.CashSessions
                    .OrderByDescending(c => c.SessionId)
                    .Where(c => c.Status == enCashSessionStatus.Open)
                    .Select(c => new LoginCashSessionResponse
                    {
                        ClosedAt = c.ClosedAt,
                        OpenedAt = c.OpenedAt,
                        SessionId = c.SessionId,
                        UserId = c.UserId,
                        Status = c.Status,
                    }).SingleOrDefault()
                }
                ));

            return await query.FirstOrDefaultAsync();
        }

        public async Task<bool> HasOpenShiftAsync(int Id)
        {
            return await Context.CashSessions
                .AnyAsync(c => c.UserId == Id &&
                c.Status == enCashSessionStatus.Open);
        }

        public async Task<string?> GetPasswordAsync(int Id)
        {
            return await Context.Users
                .Where(u=>u.Id==Id)
                .Select(u => u.PasswordHash)
                .SingleOrDefaultAsync();
        }
    }
}
