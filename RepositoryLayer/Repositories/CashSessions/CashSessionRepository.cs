using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RepositoryLayer.Repositories.CashSessions.Enums;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Repositories.CashSessions.DTOs;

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

        public async Task<GetCurrentCashSessionResponse?> GetCurrentCashSessionAsync()
        {
            var currentCashSession = await Context.CashSessions
                .OrderByDescending(s => s.SessionId)
                .Where(s => s.Status == enCashSessionStatus.Open)
                .Select(s => new GetCurrentCashSessionResponse
                {
                    OpenedAt = s.OpenedAt,
                    Duration = (DateTime.UtcNow - s.OpenedAt),
                    Status = s.Status,
                    CashierName = s.User.FullName,
                    InvoicesCount = s.Invoices.Count(),
                    OpeningCash = s.OpeningCash,
                    TotalReturns = Context.ReturnedInvoices
                        .Where(r => r.Invoice.SessionId == s.SessionId)
                        .Sum(r => r.TotalAmount),
                    TotalSales = s.Invoices.Sum(i => i.Total)
                }).SingleOrDefaultAsync();

            return currentCashSession;
        }
    }
}
