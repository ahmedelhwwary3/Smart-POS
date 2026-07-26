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

        public async Task<LoginSessionsDTO> GetLoginSessionsByUserNameAsync(string userName)
        {

            return await Context.Users
                .AsNoTracking()
                .Select(u => new LoginSessionsDTO()
                {
                    UserSession = new UserSessionDTO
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
                        PasswordExpirationDays = Context.BusinessSettings
                    .Select(s => s.PasswordExpirationDays)
                    .SingleOrDefault()
                    },
                    CashSession = Context.CashSessions
                    .OrderByDescending(c => c.SessionId)
                    .Where(c => c.Status == enCashSessionStatus.Open)
                    .Select(c => new CashSessionDTO
                    {
                        ClosedAt = c.ClosedAt,
                        OpenedAt = c.OpenedAt,
                        SessionId = c.SessionId,
                        UserId = c.UserId,
                        Status = c.Status,
                    }).SingleOrDefault()
                })
                .Where(u => u.UserSession.UserName == userName)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> HasOpenShiftAsync(int Id)
        {
            return await Context.CashSessions
                .AnyAsync(c => c.UserId == Id &&
                c.Status == enCashSessionStatus.Open);
        }
    }
}
