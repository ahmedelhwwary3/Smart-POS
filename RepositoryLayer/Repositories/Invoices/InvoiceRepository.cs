
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Repositories.Invoices.DTOs;
using RepositoryLayer.Repositories.AuditLogs.Enums;
using RepositoryLayer.Repositories.Invoices.Enums;
using RepositoryLayer.Entities;

namespace RepositoryLayer.Repositories.Invoices
{
    public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
    {

        public InvoiceRepository(SmartPOSDbContext context) : base(context) { }

        public async Task<GetDashboardResponse> GetDashboardAsync(int cashSessionId)
        {
            var sessionInvoicesQuery = Context.Invoices
                .Where(i => i.SessionId == cashSessionId);
            int sessionInvoices = await sessionInvoicesQuery
                .CountAsync();
            decimal sessionSales = await sessionInvoicesQuery
                .SumAsync(i => i.Total);

            var sessionInvoiceItemsQuery = Context.InvoiceItems
                .Where(i => i.Invoice.SessionId == cashSessionId);
            decimal sessionProfits = await sessionInvoiceItemsQuery
                .Where(i => i.Invoice.SessionId == cashSessionId)
                .SumAsync(i => (i.UnitPriceSnapshot - i.UnitCostSnapshot)*i.Quantity);

            var sessionReturnsQuery = Context.ReturnedInvoices
                .Where(r => r.Invoice.SessionId == cashSessionId);
            decimal sessionReturns = await sessionReturnsQuery
                .SumAsync(r => r.TotalAmount);

            // Who is the new customer ? 1.Not in the previous shifts  & 2.exists in current shift
            var sessionCustomerIds = sessionInvoicesQuery
                .Select(i => i.CustomerId);
            var prevSessionCustomerIds = Context.CashSessions
                .Where(s => s.SessionId != cashSessionId)
                .SelectMany(s => s.Invoices)
                .Select(i => i.CustomerId);

            var sessionNewCustomersIds = sessionCustomerIds.Except(prevSessionCustomerIds);

            int sessionCustomers = await sessionNewCustomersIds.CountAsync();

            var cashSession = await Context.CashSessions
                .Where(s => s.SessionId == cashSessionId)
                .Select(s => new DashboardCashSession
                {
                    OpenedAt = TimeOnly.FromDateTime(s.OpenedAt),
                    CashierName = s.User.FullName,
                    OpeningCash = s.OpeningCash
                }).SingleOrDefaultAsync();

            var systemAlerts = Context.AuditLogs
                .Where(a => a.CreatedByUser.CashSessions
                .Contains(Context.CashSessions.SingleOrDefault(s => s.SessionId == cashSessionId)));

            int failedLoginAttempts = await systemAlerts
             .Where(a => a.Action == enAuditLogAction.LoginFailed)
             .CountAsync();

            int lowStockProducts = await systemAlerts
             .Where(a => a.Action == enAuditLogAction.LowStockDetected)
             .CountAsync();

            int inventoryDifferences = await systemAlerts
             .Where(a => a.Action == enAuditLogAction.InventoryDifference)
             .CountAsync();

            return new GetDashboardResponse()
            {
                Statistics = new DashboardSessionStatistics()
                {
                    Invoices = sessionInvoices,
                    Sales = sessionSales,
                    Profits = sessionProfits,
                    Returns = sessionReturns,
                    Customers = sessionCustomers
                },

                CashSession = cashSession,
                SystemAlerts = new DashboardSystemAlerts()
                {
                    FailedLoginAttempts = failedLoginAttempts,
                    LowStockProducts = lowStockProducts,
                    InventoryDifferences = inventoryDifferences,
                }
            };
        }
    }
}
