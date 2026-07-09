using RepositoryLayer.Invoices;
using RepositoryLayer.Invoices.DTOs;
using RepositoryLayer.Invoices.Enums;

namespace ServiceLayer.Invoices;

public class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _repo;

    public InvoiceService(IInvoiceRepository repo)
    {
        _repo = repo;
    }

    public async Task<GetDashboardDTO> GetDashboardAsync()
    { 
        return new GetDashboardDTO()
        {
            Alerts = new List<DashboardAlertItem>()
            {
                new DashboardAlertItem(){Count = 1,Title="Title One",Type=enDashboardAlertType.FailedLogin},
                new DashboardAlertItem(){Count = 5,Title="Title Two",Type=enDashboardAlertType.LicenseExpiring},
            }, Statistics = new DashboardStatistics()
            {
                AvailableProducts = 200, TodayDelivery = 20,
                TodayTakeaway = 40, TodaySales = 3000
            }
        };
    }
}
