using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryLayer.Repositories.CashSessions.Enums;
using RepositoryLayer.Entities;

namespace RepositoryLayer.Repositories.Users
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
