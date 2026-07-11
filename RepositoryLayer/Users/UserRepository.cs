using Microsoft.EntityFrameworkCore;
using RepositoryLayer._Entities;
using RepositoryLayer.AuditLogs;
using RepositoryLayer.Entities;
using RepositoryLayer.Users.DTOs;
using System;
using System.Collections.Generic;
using RepositoryLayer.CashSessions.Enums;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Users
{
    public class UserRepository : Repository<User>, IUserRepository
    {

        public UserRepository(SmartPOSDbContext context) : base(context) { }

        public async Task<User?> GetUserSessionByUserNameAsync(string userName)
        {
            return await Context.Users
                .AsNoTracking()
                .Include(u=>u.UserPreferences)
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
