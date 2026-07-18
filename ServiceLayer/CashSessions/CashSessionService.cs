using RepositoryLayer.Repositories.CashSessions;

namespace ServiceLayer.CashSessions;

public class CashSessionService : ICashSessionService
{
    private readonly ICashSessionRepository _repo;

    public CashSessionService(ICashSessionRepository repo)
    {
        _repo = repo;
    }
}
