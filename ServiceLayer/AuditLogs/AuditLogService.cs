using RepositoryLayer.Repositories.AuditLogs;

namespace ServiceLayer.AuditLogs;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _repo;

    public AuditLogService(IAuditLogRepository repo)
    {
        _repo = repo;
    }
}
