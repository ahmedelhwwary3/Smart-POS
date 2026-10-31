using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.SuspendedInvoices.DTOs;
using RepositoryLayer.Repositories.InvoiceItems.DTOs;
using System;
using RepositoryLayer.Repositories.Customers.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryLayer.Repositories.Invoices.DTOs;

namespace RepositoryLayer.Repositories.SuspendedInvoices
{
    public class SuspendedInvoiceRepository : Repository<SuspendedInvoice>, ISuspendedInvoiceRepository
    {
        public SuspendedInvoiceRepository(SmartPOSDbContext context) : base(context)
        {

        }

        public async Task<List<GetAllCashSessionSuspendedInvoicesResponse>> GetAllCashSessionSuspendedInvoicesAsync(int sessionId)
        {
            return await Context.SuspendedInvoices
                .Where(i => i.SessionId == sessionId)
                .Select(i => new GetAllCashSessionSuspendedInvoicesResponse
                {
                    CustomerName = i.CustomerNameSnapshot,
                    TotalPrice = i.Total,
                    SuspendedInvoiceId=i.SuspendedInvoiceId,
                    ItemCount = i.SuspendedInvoiceItems.Count(),
                }).ToListAsync();
        }

        public async Task<GetCashSessionSuspendedInvoiceResponse?> GetCashSessionSuspendedInvoiceAsync(int suspendedInvoiceId)
        {
            return await Context.SuspendedInvoices
                .Where(i => i.SuspendedInvoiceId == suspendedInvoiceId)
                .Select(i => new GetCashSessionSuspendedInvoiceResponse
                {
                    SuspendedAt = i.SuspendedAt,
                    CustomerName = i.CustomerNameSnapshot,
                    DeliveryFee = i.DeliveryFee,
                    Discount = i.DiscountAmount,
                    SubTotal = i.SubTotal,
                    TotalPrice = i.Total,

                    Items=i.SuspendedInvoiceItems.Select(m=>
                    new CashSessionSuspendedInvoiceItem
                    {
                        ItemId=m.ItemId,
                        ProductName=m.ProductNameSnapshot,
                        Quantity=m.Quantity,
                        UnitPrice=m.UnitPriceSnapshot,
                        VariantName=m.VariantNameSnapshot
                    }).ToList()
                }).SingleOrDefaultAsync();
        }

        public async Task<int> GetCountByCashSessionIdAsync(int sessionId)
        {
            return await Context.SuspendedInvoices
                .Where(i => i.SessionId == sessionId)
                .CountAsync();
        }

        public async Task<GetSessionInvoiceResponse?> GetInvoiceBySuspendedInvoiceIdAsync(int suspendedInvoiceId)
        {
            return await Context.SuspendedInvoices
                .Where(i => i.SuspendedInvoiceId == suspendedInvoiceId)
                .Select(i => new GetSessionInvoiceResponse
                {
                    DiscountAmount=i.DiscountAmount,
                    DeliveryFee= i.DeliveryFee,  
                    SessionId=i.SessionId,
                    SubTotal=i.SubTotal,
                    Total=i.Total,
                    UserId=i.UserId,
                    InvoiceItems=i.SuspendedInvoiceItems.Select(m=>new AddInvoiceItemRequest
                    {
                        ProductNameSnapshot=m.ProductNameSnapshot,
                        SelectedQuantity=m.Quantity,
                        UnitPrice=m.UnitPriceSnapshot,
                        VariantId=m.VariantId,
                        VariantNameSnapshot=m.VariantNameSnapshot
                    }).ToList(),
                    Customer =new AddOrUpdateCustomerRequest
                    {
                        AddressSnapshot=i.CustomerAddressSnapshot,
                        FullNameSnapshot= i.CustomerNameSnapshot,
                        PhoneSnapshot= i.CustomerPhoneSnapshot
                    }  
                }).SingleOrDefaultAsync();
        }
    }
}
