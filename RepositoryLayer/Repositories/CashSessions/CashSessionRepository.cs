using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RepositoryLayer.Repositories.CashSessions.Enums;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.CashSessions
{
    public class CashSessionRepository : Repository<CashSession>, ICashSessionRepository
    {

        public CashSessionRepository(SmartPOSDbContext context) : base(context) { }

        public async Task<decimal?> GetLastCashSessionOpenningBalanceAsync()
        {
            return await Context.CashSessions
                .OrderByDescending(c => c.SessionId)
                .Where(c => c.Status == enCashSessionStatus.Open)
                .Select(c=>c.OpeningCash)
                .SingleOrDefaultAsync();
        }

        public async Task<bool> ExistsOpenShiftAsync()
        {
            return await Context.CashSessions
                .AnyAsync(c => c.Status == enCashSessionStatus.Open);
        } 
    }
}
