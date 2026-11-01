
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.AuditLogs.Enums;
using RepositoryLayer.Repositories.Customers.DTOs;
using RepositoryLayer.Repositories.InvoiceItems.DTOs;
using RepositoryLayer.Repositories.Invoices.DTOs;
using RepositoryLayer.Repositories.Invoices.Enums;

namespace RepositoryLayer.Repositories.Invoices
{
    public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
    {

        public InvoiceRepository(SmartPOSDbContext context) : base(context) { }

        public async Task<GetInvoiceCountsResponse?> GetNumberCountAsync(GetInvoiceNumberCountRequest request)
        {
            return request.InvoiceId.HasValue ?
                await Context.Invoices
                .AsNoTracking()
                .Where(i => i.InvoiceId == request.InvoiceId)
                .Select(i => new GetInvoiceCountsResponse
                {
                    Current = i.InvoiceNumber,
                    Total = Context.Invoices
                    .Where(i => i.SessionId == request.SessionId)
                    .Count()
                }).SingleOrDefaultAsync() :

                await Context.Invoices
                .AsNoTracking()
                .OrderByDescending(i => i.InvoiceId)
                .Select(i => new GetInvoiceCountsResponse
                {
                    Current = i.InvoiceNumber,
                    Total = Context.Invoices
                    .Where(i => i.SessionId == request.SessionId)
                    .Count()
                }).FirstOrDefaultAsync(); 
        }

        public async Task<GetDashboardResponse> GetDashboardAsync(int cashSessionId)
        {
            //1.Invoices Count & Change Percentage
            var sessionInvoicesQuery = Context.Invoices
                .Where(i => i.SessionId == cashSessionId);
            int sessionInvoicesCount = await sessionInvoicesQuery
                .CountAsync();
            int prevSessionInvoicesCount = await Context.CashSessions
             .Where(s => s.SessionId != cashSessionId)
             .OrderByDescending(s => s.SessionId)
             .Select(s => s.Invoices.Count())
             .FirstOrDefaultAsync();
            decimal sessionInvoicesChangePercent = prevSessionInvoicesCount > 0 ?
                (decimal)(sessionInvoicesCount - prevSessionInvoicesCount) / prevSessionInvoicesCount : 0;

            //2.Sales Count & Change Percentage
            decimal sessionSales = await sessionInvoicesQuery
                .SumAsync(i => i.Total);
            decimal prevSessionSalesCount = await Context.CashSessions
              .Where(s => s.SessionId < cashSessionId)
              .OrderByDescending(s => s.SessionId)
                   .Select(s => s.Invoices.Sum(i => i.Total))
              .FirstOrDefaultAsync();
            decimal sessionSalesChangePercent = prevSessionSalesCount > 0 ?
                (decimal)(sessionSales - prevSessionSalesCount) / prevSessionSalesCount : 0;

            //3.Profits Count & Change Percentage
            var sessionInvoiceItemsQuery = Context.InvoiceItems
                .Where(i => i.Invoice.SessionId == cashSessionId);
            decimal sessionProfits = await sessionInvoiceItemsQuery
                .SumAsync(i => (i.UnitPriceSnapshot - i.UnitCostSnapshot) * i.Quantity);
            decimal prevSessionProfitsCount = await Context.CashSessions
                .Where(s => s.SessionId < cashSessionId)
                .OrderByDescending(s => s.SessionId)
                .Select(s => s.Invoices
                    .SelectMany(i => i.InvoiceItems)
                    .Sum(i => (i.UnitPriceSnapshot - i.UnitCostSnapshot) * i.Quantity))
                .FirstOrDefaultAsync();
            decimal sessionProfitsChangePercent = prevSessionProfitsCount > 0 ?
                (decimal)(sessionProfits - prevSessionProfitsCount) / prevSessionProfitsCount : 0;

            //4.Returns Count & Change Percentage
            var sessionReturnsQuery = Context.ReturnedInvoices
                .Where(r => r.Invoice.SessionId == cashSessionId);
            decimal sessionReturns = await sessionReturnsQuery
                .SumAsync(r => r.TotalAmount);
            decimal prevSessionReturnsCount = await Context.ReturnedInvoices
                .Where(s => s.Invoice.SessionId < cashSessionId)
                .GroupBy(s => s.Invoice.SessionId)
                .OrderByDescending(s => s.Key)
                .Select(s => s.Sum(r => r.TotalAmount))
                .FirstOrDefaultAsync();
            decimal returnsChangePercentage = prevSessionReturnsCount > 0 ?
                (decimal)(sessionReturns - prevSessionReturnsCount) / prevSessionReturnsCount : 0;

            //5.Customers Count & Change Percentage
            // Who is the new customer ? 1.Not in the previous shifts  & 2.exists in current shift
            int prevSessionId = await Context.CashSessions
               .Where(s => s.SessionId < cashSessionId)
               .OrderByDescending(s => s.SessionId)
               .Select(s => s.SessionId)
               .FirstOrDefaultAsync();

            var sessionCustomerIds = sessionInvoicesQuery
                .Select(i => i.CustomerId)
                .Distinct();
            var prevSessionAllCustomerIds = Context.CashSessions
                .Where(s => s.SessionId < cashSessionId)
                .SelectMany(s => s.Invoices)
                .Select(i => i.CustomerId)
                .Distinct();
            var twoSessionsAgoAllCustomerIds = Context.CashSessions
                .Where(s => s.SessionId < cashSessionId && s.SessionId < prevSessionId)
                .SelectMany(s => s.Invoices)
                .Select(i => i.CustomerId)
                .Distinct();

            var sessionNewCustomersIds = sessionCustomerIds
                .Except(prevSessionAllCustomerIds);
            int sessionNewCustomersCount = await sessionNewCustomersIds
                .CountAsync();
            int prevSessionNewCustomersCount = await Context.CashSessions
                .Where(s => s.SessionId < cashSessionId)
                .OrderByDescending(s => s.SessionId)// previous session
                .Select(s => (s.Invoices
                    .Select(i => i.CustomerId)
                    .Distinct()// previous session customers
                    .Except(twoSessionsAgoAllCustomerIds)) // previous session new customers
                    .Count())// new prev session customers count
                .FirstOrDefaultAsync();// only last one
            decimal sessionCustomersChangePercent = prevSessionNewCustomersCount > 0 ?
                (decimal)(sessionNewCustomersCount - prevSessionNewCustomersCount) / prevSessionNewCustomersCount : 0;

            //6.Cash Session Details
            var cashSession = await Context.CashSessions
                .Where(s => s.SessionId == cashSessionId)
                .Select(s => new DashboardCashSession
                {
                    OpenedAt = TimeOnly.FromDateTime(s.OpenedAt),
                    CashierName = $"{s.User.FullName} ({s.User.UserName})",
                    OpeningCash = s.OpeningCash
                }).SingleOrDefaultAsync();

            var systemAlerts = Context.AuditLogs
                .Where(a =>
                a.CreatedByUser.CashSessions
                .Any(s => s.SessionId == cashSessionId));

            //7.System Alerts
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
                    InvoicesCount = sessionInvoicesCount,
                    InvoicesChangePercentage = sessionInvoicesChangePercent,

                    TotalSales = sessionSales,
                    SalesChangePercentage = sessionSalesChangePercent,

                    TotalProfits = sessionProfits,
                    ProfitsChangePercentage = sessionProfitsChangePercent,

                    TotalReturns = sessionReturns,
                    ReturnsChangePercentage = returnsChangePercentage,

                    CustomersCount = sessionNewCustomersCount,
                    CustomersChangePercentage = sessionCustomersChangePercent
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

        public async Task<GetSessionInvoiceResponse?> GetSessionInvoiceAsync(GetSessionInvoiceRequest request)
        {  
            var query = Context.Invoices
                .AsNoTracking()
                .Where(i => i.SessionId == request.SessionId)
                .Select(i => new GetSessionInvoiceResponse
                {
                    Customer = new AddOrUpdateCustomerRequest
                    {
                        AddressSnapshot = i.CustomerAddressSnapshot,
                        FullNameSnapshot = i.CustomerNameSnapshot,
                        PhoneSnapshot = i.CustomerPhoneSnapshot
                    },

                    InvoiceItems = i.InvoiceItems
                    .Select(item => new AddInvoiceItemRequest
                    {
                        ProductNameSnapshot = item.ProductNameSnapshot,
                        SelectedQuantity = item.Quantity,
                        UnitPrice = item.UnitPriceSnapshot,
                        VariantId = item.VariantId,
                        VariantNameSnapshot = item.VariantNameSnapshot
                    }).ToList(),

                    DiscountAmount = i.DiscountAmount,
                    PaymentMethod = i.PaymentMethod,
                    DeliveryFee = i.DeliveryFee,
                    InvoiceId = i.InvoiceId,

                    SubTotal = i.SubTotal,
                    Total = i.Total,

                    UserId = i.UserId,
                    SessionId = i.SessionId,
                    InvoiceNumber=i.InvoiceNumber
                });

            return request.Status switch
            {
                enSessionInvoiceStatus.Previous => await query
                    .Where(i => i.InvoiceId < request.InvoiceId)
                    .OrderByDescending(i => i.InvoiceId)
                    .FirstOrDefaultAsync(),

                enSessionInvoiceStatus.Next => await query
                    .Where(i => i.InvoiceId > request.InvoiceId)
                    .OrderBy(i => i.InvoiceId)
                    .FirstOrDefaultAsync(),

                _ => await query // Last
                    .OrderByDescending(i => i.InvoiceId)
                    .FirstOrDefaultAsync()
            };
        }

        public async Task<GetSessionInvoiceResponse?> GetSessionInvoiceByNumberAsync(GetSessionInvoiceByNumberRequest request)
        {
            var query = Context.Invoices
                .AsNoTracking()
                .Where(i => i.SessionId == request.SessionId && i.InvoiceNumber == request.InvoiceNumber)
                .Select(i => new GetSessionInvoiceResponse
                {
                    Customer = new AddOrUpdateCustomerRequest
                    {
                        AddressSnapshot = i.CustomerAddressSnapshot,
                        FullNameSnapshot = i.CustomerNameSnapshot,
                        PhoneSnapshot = i.CustomerPhoneSnapshot
                    },

                    InvoiceItems = i.InvoiceItems
                    .Select(item => new AddInvoiceItemRequest
                    {
                        ProductNameSnapshot = item.ProductNameSnapshot,
                        SelectedQuantity = item.Quantity,
                        UnitPrice = item.UnitPriceSnapshot,
                        VariantId = item.VariantId,
                        VariantNameSnapshot = item.VariantNameSnapshot
                    }).ToList(),

                    DiscountAmount = i.DiscountAmount,
                    PaymentMethod = i.PaymentMethod,
                    DeliveryFee = i.DeliveryFee,
                    InvoiceId = i.InvoiceId,

                    SubTotal = i.SubTotal,
                    Total = i.Total,

                    UserId = i.UserId,
                    SessionId = i.SessionId,
                    InvoiceNumber= i.InvoiceNumber
                });

            return await query.SingleOrDefaultAsync();
        }

    }
}
