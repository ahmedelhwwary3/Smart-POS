using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.Authentication.DTOs;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using RepositoryLayer.Repositories.CashSessions.Enums;
using RepositoryLayer.Repositories.CashSessions.Results;

namespace ServiceLayer.CashSessions;

public interface ICashSessionService
{
    Task<GetCashSessionOpeningResponse?> GetCashSessionOpenningDataAsync();
    Task<OpenNewShiftResult> OpenNewShiftAsync(OpenCashSessionRequest dto);
    Task<GetCurrentCashSessionResponse?> GetCurrentCashSessionAsync();
    Task<GetTransferCashSessionDetailsResponse?> GetTransferCashSessionDetailsAsync();
    Task<enTransferCashSessionStatus> TransferCashSessionCashierAsync(int cashierId);
    Task<enForceCloseCashSessionStatus> ForceCloseCashSessionAsync();
    Task<LoginCashSessionResponse?> GetLoginCashSessionAsync();
    public Task<DateOnly> GetCashSessionBusinessDateAsync();

}
