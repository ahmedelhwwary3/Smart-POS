using RepositoryLayer.Repositories.CashSessions.DTOs;
using RepositoryLayer.Repositories.CashSessions.Enums;
using RepositoryLayer.Repositories.CashSessions.Results;

namespace ServiceLayer.CashSessions;

public interface ICashSessionService
{
    Task<decimal?> GetLastCashSessionOpenningBalanceAsync();
    Task<OpenNewShiftResult> OpenNewShiftAsync(OpenNewShiftRequest dto);
    Task<GetCurrentCashSessionResponse?> GetCurrentCashSessionAsync();
}
