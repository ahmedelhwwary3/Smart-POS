using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryLayer.Repositories.CashSessions.Enums;
using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.Users.DTOs;
using RepositoryLayer.Repositories.CashSessions.DTOs;

namespace RepositoryLayer.Repositories.Users
{
    public class UserRepository : Repository<User>, IUserRepository
    {

        public UserRepository(SmartPOSDbContext context) : base(context) { }

        public async Task<UserSessionDTO?> GetUserSessionByUserNameAsync(string userName)
        {
            return await Context.Users
                .AsNoTracking()
                .Select(u => new UserSessionDTO
                {
                    UserName = u.UserName,
                    Id = u.Id,
                    Language = u.UserPreferences.Language,
                    Theme = u.UserPreferences.Theme,
                    Permissions = u.Permissions,
                    Role = u.Role,
                    Status = u.Status,
                    PasswordHash=u.PasswordHash,
                    CashSession = Context.CashSessions
                    .Where(c =>
                    c.User.UserName == userName && c.Status == enCashSessionStatus.Open)
                    .Select(c => new CashSessionDTO
                    {
                        ClosedAt = c.ClosedAt,
                        OpenedAt = c.OpenedAt,
                        SessionId = c.SessionId,
                        UserId = c.UserId,
                        Status= c.Status,
                    }).SingleOrDefault()
                })
                .Where(u => u.UserName == userName)
                .SingleOrDefaultAsync();
        }

        public async Task<bool> HasOpenShiftAsync(int Id)
        {
            return await Context.CashSessions
                .AnyAsync(c => c.UserId == Id &&
                c.Status == enCashSessionStatus.Open);
        }
    }
}
