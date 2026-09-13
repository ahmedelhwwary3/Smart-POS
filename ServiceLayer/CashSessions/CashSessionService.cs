using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.BusinessSettings;
using RepositoryLayer.Repositories.CashSessions;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using RepositoryLayer.Repositories.CashSessions.Enums;
using RepositoryLayer.Repositories.CashSessions.Results;
using ServiceLayer.BusinessSettings;

namespace ServiceLayer.CashSessions;

public class CashSessionService : ICashSessionService
{
    private readonly ICashSessionRepository _repo;
    private readonly IBusinessSettingsRepository _settingsRepo;
    private readonly IBusinessSettingService _settingService;

    public CashSessionService(
        ICashSessionRepository repo,
        IBusinessSettingsRepository settingsRepo,
        IBusinessSettingService settingsService)
    {
        _repo = repo;
        _settingsRepo= settingsRepo;
        _settingService= settingsService;
    }

    public async Task<GetCashSessionOpeningResponse?> GetCashSessionOpenningDataAsync()
    {
        return await _repo.GetCashSessionOpenningDataAsync();
    }

    public async Task<OpenNewShiftResult> 
        OpenNewShiftAsync(OpenCashSessionRequest request)
    {
        if (request.OpeningCash < 0)
            return new OpenNewShiftResult(enOpenCashSessionStatus.NegativeCashBalance);

        bool openShiftExists = await _repo.ExistsOpenShiftAsync();
        if (openShiftExists)
            return new OpenNewShiftResult(enOpenCashSessionStatus.OpenShiftExists);

        var cashSession = new CashSession
        {
            UserId= request.UserId,
            OpenedAt=DateTime.UtcNow,
            BusinessDate=await GetCashSessionBusinessDateAsync(),
            OpeningCash= request.OpeningCash,
            Status=enCashSessionStatus.Open
        };
         
        await _repo.AddAsync(cashSession);
        int affectedRows = await _repo.SaveChangesAsync();

        var cashSessionResponse = new LoginCashSessionResponse
        {
            OpenedAt = cashSession.OpenedAt,
            SessionId = cashSession.SessionId,
            Status = cashSession.Status,
            UserId = cashSession.UserId
        };

        return new OpenNewShiftResult(
            enOpenCashSessionStatus.Succeeded, cashSessionResponse);
    }

    

    public async Task<GetCurrentCashSessionResponse?>
        GetCurrentCashSessionAsync()
    {
       return await _repo.GetCurrentCashSessionAsync(); 
    }

    public async Task<GetTransferCashSessionDetailsResponse?>
        GetTransferCashSessionDetailsAsync()
    {
        return await _repo.GetTransferCashSessionDetailsAsync();
    }

    public async Task<enTransferCashSessionStatus> 
        TransferCashSessionCashierAsync(int cashieId)
    {
        if (cashieId <= 0)
            return enTransferCashSessionStatus.InvalidCashierId;

        var currentCashSession = await _repo.GetOpenCashSessionAsync();
        if(currentCashSession== null) 
            return enTransferCashSessionStatus.OpenSessionNotFound;

        if(currentCashSession.UserId==cashieId)
            return enTransferCashSessionStatus.CashierIdNotChanged;
        currentCashSession.UserId=cashieId;
        int affectedRows= await _repo.SaveChangesAsync();
        return enTransferCashSessionStatus.Succeeded;
    }

    public async Task<enForceCloseCashSessionStatus>
        ForceCloseCashSessionAsync()
    {
        var currentCashSession = await _repo.GetOpenCashSessionAsync();
        if (currentCashSession == null)
            return enForceCloseCashSessionStatus.OpenSessionNotFound;

        currentCashSession.Status = enCashSessionStatus.Closed;
        currentCashSession.ClosedAt= DateTime.UtcNow;
        int affectedRows = await _repo.SaveChangesAsync();
        return enForceCloseCashSessionStatus.Succeeded;
    }

    public async Task<LoginCashSessionResponse?> 
        GetLoginCashSessionAsync()
    {
        return await _repo.GetLoginCashSessionByUserIdAsync();
    }

    public async Task<DateOnly> GetCashSessionBusinessDateAsync()
    {
        // Business date means date than shist must start on
        TimeOnly startTime = await _settingsRepo
            .GetBusinessDateStartTimeAsync();

        DateTime dateTimeNow = DateTime.UtcNow;

        var currentTime = TimeOnly.FromDateTime(dateTimeNow);
        if (currentTime < startTime)
            return DateOnly.FromDateTime(dateTimeNow.AddDays(-1));

        return DateOnly.FromDateTime(dateTimeNow);
    }
}
