 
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

            var sessionTakeawayInvoicesQuery = Context.Invoices
                .Where(i => i.SessionId == cashSessionId &&
                i.CustomerId == null);

            var sessionDeliveryInvoicesQuery = Context.Invoices
                .Where(i => i.SessionId == cashSessionId &&
                i.CustomerId != null);

            decimal sessionTakeawayinvoicesSales =
                await sessionTakeawayInvoicesQuery.SumAsync(i => i.Total);
            decimal sessionDeliveryInvoicesSales =
                await sessionDeliveryInvoicesQuery.SumAsync(i => i.Total);

            int sessionTakeawayinvoicesCount =
                await sessionTakeawayInvoicesQuery.CountAsync();
            int sessionDeliveryinvoicesCount =
                await sessionDeliveryInvoicesQuery.CountAsync();

            // Who is the new customer ? 1.Not in the previous shifts  & 2.exists in current shift
            var sessionCustomerIds = sessionDeliveryInvoicesQuery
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
                Statistics = new DashboardTodayStatistics()
                {
                    DeliveryInvoices = sessionDeliveryinvoicesCount,
                    DeliverySales = sessionDeliveryInvoicesSales,
                    TakeawayInvoices = sessionTakeawayinvoicesCount,
                    TakeawaySales = sessionTakeawayinvoicesSales,
                    NewCustomers = newCustomersCount
                },
                FailedLoginAlerts = failedLoginAlert,
                LowStockAlerts = lowStockAlerts
            };
        }
    }
}
