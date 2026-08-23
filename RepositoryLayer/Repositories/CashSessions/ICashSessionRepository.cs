
using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.CashSessions
{
    public interface ICashSessionRepository : IRepository<CashSession>
    {
        Task<GetCashSessionOpeningResponse?> GetCashSessionOpenningDataAsync();
        Task<bool> ExistsOpenShiftAsync();
        Task<GetCurrentCashSessionResponse?> GetCurrentCashSessionAsync();
        Task<GetTransferCashSessionDetailsResponse?> GetTransferCashSessionDetailsAsync();
        Task<CashSession> GetOpenCashSessionAsync();
        Task<LoginCashSessionResponse?> GetLoginCashSessionByUserIdAsync(int userId);
    }
}
