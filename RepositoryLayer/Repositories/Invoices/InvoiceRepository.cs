 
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
            // 1- failedLoginAlert
            var failedLoginAlert = await Context.AuditLogs
                .Where(a => a.Action == enAuditLogAction.LoginFailed && a.ReviewedAt == null)
                .GroupBy(a => new { a.CreatedByUserId, a.CreatedByUser.UserName })
                .Select(g => new DashboardFailedLoginAlertItem
                {
                    FailedAttemptsCount = g.Count(),
                    UserId = g.Key.CreatedByUserId,
                    UserName = g.Key.UserName,
                }).ToListAsync();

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
                .SumAsync(i => i.UnitProfitSnapshot);

            // Who is the new customer ? 1.Not in the previous shifts  & 2.exists in current shift
            var sessionCustomerIds = sessionInvoicesQuery
                .Select(i => i.CustomerId);

            var prevSessionCustomerIds = Context.CashSessions
                .Where(s => s.SessionId != cashSessionId)
                .SelectMany(s => s.Invoices)
                .Select(i => i.CustomerId);

            var sessionNewCustomersIds = sessionCustomerIds.Except(prevSessionCustomerIds);
            // 2-newCustomersCount
            int newCustomersCount = await sessionNewCustomersIds.CountAsync();

            // 3-LowStockAlerts
            var lowStockAlerts = await Context.ProductVariants
                .Where(v => v.Quantity <= v.MinimumQuantity)
                .Select(v =>
            new DashboardLowStockAlertItem
            {
                Barcode = v.Barcode,
                Quantity = v.Quantity,
                MinimumQuantity = v.MinimumQuantity,
                VariantId = v.VariantId,
                ProductName = v.Product.Name,
                VariantName = v.Name
            }).ToListAsync();

            return new GetDashboardResponse()
            {
                //Statistics = new DashboardTodayStatistics()
                //{
                //    Invoices = sessionInvoices,
                //    Sales = sessionSales,
                //    Profits = sessionProfits,
                //    Returns = sessionTakeawayinvoicesCount, 
                //    Customers = newCustomersCount
                //}, CashSession =,
                //SystemAlerts=
            };
        }
    }
}
