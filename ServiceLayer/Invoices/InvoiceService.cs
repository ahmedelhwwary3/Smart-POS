
using RepositoryLayer.Entities;
using RepositoryLayer.Enums;
using RepositoryLayer.Repositories.Customers;
using RepositoryLayer.Repositories.Customers.Enums;
using RepositoryLayer.Repositories.InvoiceNumberCounters;
using RepositoryLayer.Repositories.Invoices;
using RepositoryLayer.Repositories.Invoices.DTOs;
using RepositoryLayer.Repositories.ProductVariants;
using ServiceLayer.CashSessions;
using ServiceLayer.Customers;

namespace ServiceLayer.Invoices;

public class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _repo; 
    private readonly ICashSessionService _cashSessionService;
    private readonly IInvoiceNumberCounterRepository _invoiceNumberCounterRepo;
    private readonly IProductVariantRepository _variantRepo;
    private readonly ICustomerService _customerService;

    public InvoiceService(
        IInvoiceRepository repo, 
        ICashSessionService cashSessionService,
        IInvoiceNumberCounterRepository invoiceNumberCounterRepo,
        IProductVariantRepository variantRepo,
        ICustomerService customerService)
    {
        _repo = repo; 
        _cashSessionService=cashSessionService;
        _invoiceNumberCounterRepo = invoiceNumberCounterRepo;
        _variantRepo = variantRepo;
        _customerService= customerService;
    }

    public async Task<bool> AddAsync(AddInvoiceRequest request)
    {
        var invoice = new Invoice();
        
        int lastInvoiceNumber = await _invoiceNumberCounterRepo
            .GetLastInvoiceNumberAsync(request.SessionId);
        var customerResult =await _customerService
            .AddOrUpdateCustomerAsync(request.Customer);

        if (customerResult.Status != enAddOrUpdateCustomerStatus.Empty)
        {
            invoice.CustomerId = customerResult.CustomerId; 
        }

        _repo.ChangeAutoDetectChangesStatus(false);
        //2. invoice & businessDate & counter
        invoice.SessionId = request.SessionId;
        invoice.UserId = request.UserId; 

        invoice.Status = enRecordStatus.Active;
        invoice.CustomerPhoneSnapshot= request?.Customer?.PhoneSnapshot;
        invoice.CustomerNameSnapshot = request?.Customer?.FullNameSnapshot;
        invoice.CustomerAddressSnapshot = request?.Customer?.AddressSnapshot;

        var businessDate = await _cashSessionService.GetCashSessionBusinessDateAsync();
        invoice.BusinessDate = businessDate;
        var invoiceNumberCounter = new InvoiceNumberCounter
        {
            SessionId=request.SessionId, 
            LastNumber = lastInvoiceNumber + 1
        };  
        await _invoiceNumberCounterRepo.AddAsync(invoiceNumberCounter);

        invoice.PaymentMethod = request.PaymentMethod;
        invoice.DeliveryFee= request?.DeliveryFee;
        invoice.DiscountAmount= request?.DiscountAmount;
        invoice.InvoiceNumber = invoiceNumberCounter.LastNumber;

        //4. invoice items 
        foreach (var addedItem in request.InvoiceItems)
        {
            var invoiceItem = new InvoiceItem
            {
                ProductNameSnapshot = addedItem.ProductNameSnapshot,
                Quantity = addedItem.SelectedQuantity, 
                VariantId= addedItem.VariantId,
                VariantNameSnapshot= addedItem.VariantNameSnapshot,
                UnitPriceSnapshot= addedItem.UnitPrice,
                UnitCostSnapshot = await _variantRepo.GetCostPriceByIdAsync(addedItem.VariantId),  
            };
            //5. update stock
            var stockVariant = await _variantRepo.FindAsync(invoiceItem.VariantId);
            if (stockVariant.Quantity < invoiceItem.Quantity)
                throw new Exception();

            stockVariant.Quantity -= invoiceItem.Quantity;
            invoice.InvoiceItems.Add(invoiceItem);
        }

        invoice.SubTotal = invoice.InvoiceItems.Sum(i => i.UnitPriceSnapshot * i.Quantity);
        invoice.Total = invoice.SubTotal - invoice?.DiscountAmount?? 0 + invoice?.DeliveryFee??0; 
        //6. save
        _repo.ChangeAutoDetectChangesStatus(true);
        await _repo.AddAsync(invoice);
        int affectedRows= await _repo.SaveChangesAsync();
        return true;
    }

    public async Task<GetInvoiceCountsResponse?> GetCountAsync(GetInvoiceNumberCountRequest request)
    {
        return await _repo.GetNumberCountAsync(request);
    }

    public async Task<GetDashboardResponse> GetDashboardAsync(int cashSessionId)
    { 
        return await _repo.GetDashboardAsync(cashSessionId);
    }

    public async Task<GetSessionInvoiceResponse?> GetSessionInvoiceAsync(GetSessionInvoiceRequest request)
    {
        return await _repo.GetSessionInvoiceAsync(request);
    }

    public async Task<GetSessionInvoiceResponse?> GetSessionInvoiceByNumberAsync(GetSessionInvoiceByNumberRequest request)
    {
        return await _repo.GetSessionInvoiceByNumberAsync(request);
    }
}
