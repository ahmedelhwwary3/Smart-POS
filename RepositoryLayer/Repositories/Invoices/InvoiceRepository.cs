 
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Repositories.Invoices.DTOs;
using RepositoryLayer.Repositories.Invoices.Enums;
using RepositoryLayer.Entities;

namespace RepositoryLayer.Repositories.Invoices
{
    public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
    {

        public InvoiceRepository(SmartPOSDbContext context) : base(context) { }

        public async Task<GetDashboardDTO> GetDashboardAsync()
        {
            var alerts = await Context.AuditLogs.Select(a => new DashboardAlertItem()
            {
                Title = a.Details,
                Type = enDashboardAlertType.LowStock,
                Count = 1
            }).ToListAsync();

            var takeawayinvoicesQuery = Context.Invoices
                .Where(i => i.SessionId == 1/*SessionId Param*/ &&
                i.CustomerId ==null);

            var deliveryInvoicesQuery = Context.Invoices
                .Where(i => i.SessionId == 1 &&
                i.CustomerId != null);

            decimal takeawayinvoicesSales = await takeawayinvoicesQuery.SumAsync(i => i.Total);
            decimal deliveryInvoicesSales = await deliveryInvoicesQuery.SumAsync(i => i.Total);

            int takeawayinvoicesCount = await takeawayinvoicesQuery.CountAsync();
            int deliveryinvoicesCount = await deliveryInvoicesQuery.CountAsync();

            int newClientsCount = await Context.Invoices
                .Where(i => i.SessionId == 1 /* && customer not have prev invoices before this session*/)
                .CountAsync();

            return new GetDashboardDTO()
            {
                Alerts=alerts,
                Statistics=new DashboardTodayStatistics()
                {
                    DeliveryInvoices=deliveryinvoicesCount,
                    DeliverySales=deliveryInvoicesSales,
                    TakeawayInvoices=takeawayinvoicesCount,
                    TakeawaySales=takeawayinvoicesSales,
                    NewClients=newClientsCount
                }
            };
        }
    }
}
