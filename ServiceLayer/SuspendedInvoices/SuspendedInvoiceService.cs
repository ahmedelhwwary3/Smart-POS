using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.BusinessSettings;
using RepositoryLayer.Repositories.ProductVariants;
using RepositoryLayer.Repositories.SuspendedInvoices;
using RepositoryLayer.Repositories.SuspendedInvoices.DTOs;
using ServiceLayer.BusinessSettings;
using ServiceLayer.CashSessions;
using ServiceLayer.Customers;
using System;
using RepositoryLayer.Repositories.Customers.Enums;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryLayer.Repositories.Invoices.DTOs;
using RepositoryLayer.Repositories.SuspendedInvoiceItems;

namespace ServiceLayer.SuspendedInvoices
{
    public class SuspendedInvoiceService:ISuspendedInvoiceService
    {
        private readonly ISuspendedInvoiceRepository _repo;
        private readonly ICustomerService _customerService; 
        private readonly ICashSessionService _cashSessionService;
        private readonly ISuspendedInvoiceItemRepository _suspendedInvoiceItemRepo; 
        public SuspendedInvoiceService(
            ISuspendedInvoiceRepository repo,
            ICustomerService customerService,
            ICashSessionService cashSessionService,
            IProductVariantRepository variantRepo,
            ISuspendedInvoiceItemRepository suspendedInvoiceItemRepo)
        {
            _repo= repo;
            _customerService= customerService;
            _cashSessionService = cashSessionService;
            _suspendedInvoiceItemRepo = suspendedInvoiceItemRepo;
        }
        public async Task AddAsync(AddSuspendedInvoiceRequest request)
        { 
            //1. customer
            var customerResult = await _customerService
                .AddOrUpdateCustomerAsync(request.Customer);
            var suspendedInvoice = new SuspendedInvoice();  
            if(customerResult.Status != enAddOrUpdateCustomerStatus.Empty)
            {
                suspendedInvoice.CustomerId = customerResult.CustomerId; 
            }
            //2. disable autoDetectChagnes
            _repo.ChangeAutoDetectChangesStatus(false); 
            suspendedInvoice.CustomerAddressSnapshot = request.Customer.AddressSnapshot;
            suspendedInvoice.CustomerNameSnapshot = request.Customer.FullNameSnapshot;
            suspendedInvoice.CustomerPhoneSnapshot = request.Customer.PhoneSnapshot;
            suspendedInvoice.CustomerId = customerResult.CustomerId;
            suspendedInvoice.UserId = request.UserId;
            suspendedInvoice.SessionId = request.SessionId;
            suspendedInvoice.DeliveryFee = request.DeliveryFee;
            suspendedInvoice.DiscountAmount = request.DiscountAmount;
            suspendedInvoice.LastModifiedAt = DateTime.UtcNow;
            suspendedInvoice.SuspendedAt = DateTime.UtcNow;
            suspendedInvoice.BusinessDate = await _cashSessionService.GetCashSessionBusinessDateAsync();

            //3. items
            foreach (var item in request.SuspendedInvoiceItems )
            {
                var suspendedInvoiceItem = new SuspendedInvoiceItem
                {
                    ProductNameSnapshot = item.ProductNameSnapshot,
                    Quantity = item.SelectedQuantity,
                    VariantId = item.VariantId,
                    VariantNameSnapshot = item.VariantNameSnapshot,
                    UnitPriceSnapshot = item.UnitPrice, 
                }; 
                suspendedInvoice.SuspendedInvoiceItems.Add(suspendedInvoiceItem);
            }

            //4. total , subtotal
            suspendedInvoice.SubTotal = suspendedInvoice.SuspendedInvoiceItems.Sum(i => i.UnitPriceSnapshot * i.Quantity);
            suspendedInvoice.Total = suspendedInvoice.SubTotal - suspendedInvoice?.DiscountAmount ?? 0 + suspendedInvoice?.DeliveryFee ?? 0;

            //5. enable detect changes + save  
            _repo.ChangeAutoDetectChangesStatus(true);  
            await _repo.AddAsync(suspendedInvoice);
            await _repo.SaveChangesAsync();
        }

        public async Task<List<GetAllCashSessionSuspendedInvoicesResponse>> GetAllCashSessionSuspendedInvoicesAsync(int sessionId)
        {
            return await _repo.GetAllCashSessionSuspendedInvoicesAsync(sessionId);
        }

        public async Task<GetCashSessionSuspendedInvoiceResponse?> GetCashSessionSuspendedInvoiceAsync(int suspendedInvoiceId)
        {
            return await _repo.GetCashSessionSuspendedInvoiceAsync(suspendedInvoiceId);
        }

        public async Task<int> GetCountByCashSessionIdAsync(int sessionId)
        {
            return await _repo.GetCountByCashSessionIdAsync(sessionId);
        }

        public async Task<GetSessionInvoiceResponse?> CompleteSuspendedInvoiceBySuspendedIdAsync(int suspendedInvoiceId)
        { 
            // store invoice data
            var invoice= await _repo.GetInvoiceBySuspendedInvoiceIdAsync(suspendedInvoiceId);
            // avoid n+1
            _repo.ChangeAutoDetectChangesStatus(false);
            var itemIDs = await _suspendedInvoiceItemRepo.GetSuspendedInvoiceItemIDsAsync(suspendedInvoiceId);
            foreach (int Id in itemIDs)
            {
                await _suspendedInvoiceItemRepo.DeleteAsync(Id);
            }
            await _repo.DeleteAsync(suspendedInvoiceId);
            // enable detecting to save changes
            _repo.ChangeAutoDetectChangesStatus(true);
            int affectedRows = await _repo.SaveChangesAsync();
            return invoice;
        }
    }
}
