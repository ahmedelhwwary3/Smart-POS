using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RepositoryLayer.Repositories.CashSessions.Enums;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Enums;
using RepositoryLayer.Repositories.CashSessions.DTOs;

namespace RepositoryLayer.Repositories.CashSessions
{
    public class CashSessionRepository : Repository<CashSession>, ICashSessionRepository
    {

        public CashSessionRepository(SmartPOSDbContext context) : base(context) { }

        public async Task<GetCashSessionOpeningResponse?> GetCashSessionOpenningDataAsync()
        {
            return await Context.CashSessions
                .OrderByDescending(c => c.SessionId)
                .Where(c => c.Status == enCashSessionStatus.Open)
                .Select(c => new GetCashSessionOpeningResponse
                {
                    MaxCashSessionOpeningBalance=Context.BusinessSettings
                        .Select(s => s.MaxCashSessionOpeningBalance)
                        .SingleOrDefault(),
                    OpeningCash=c.OpeningCash
                })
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

        public async Task<GetTransferCashSessionDetailsResponse?> GetTransferCashSessionDetailsAsync()
        {
            string? sessionCashierName = await Context.CashSessions
                .Where(s => s.Status == enCashSessionStatus.Open && s.User.Status==enRecordStatus.Active)
                .OrderByDescending(s => s.SessionId)
                .Select(s => $"{s.User.FullName} ({s.User.UserName})")
                .SingleOrDefaultAsync();

            if (sessionCashierName is null)
                return null;

            var cashiers = await Context.Users
                .OrderBy(u => u.FullName)
                .ThenBy(u => u.UserName)
                .Select(u => new CashierLookUpResponse
                {
                    CashierId = u.Id,
                    FullName = $"{u.FullName} ({u.UserName})",
                }).ToListAsync();
            if (cashiers.Count <= 0) return null;

            return new GetTransferCashSessionDetailsResponse
            {
                CashierFullName = sessionCashierName,
                Cashiers = cashiers
            };
        }

        public async Task<CashSession?> GetOpenCashSessionAsync()
        {
            return await Context.CashSessions 
                .Where(s => s.Status == enCashSessionStatus.Open)
                .OrderByDescending(s => s.SessionId)
                .SingleOrDefaultAsync();
        }

        public async Task<LoginCashSessionResponse?> GetLoginCashSessionByUserIdAsync()
        {
            return await Context.CashSessions
                .Where(s => s.Status == enCashSessionStatus.Open) 
                .OrderByDescending(s => s.SessionId)
                .Select(s => new LoginCashSessionResponse
                {
                    UserId = s.UserId,
                    ClosedAt = s.ClosedAt,
                    SessionId = s.SessionId,
                    Status = s.Status,
                    OpenedAt = s.OpenedAt
                }).SingleOrDefaultAsync();
        }
    }
}
