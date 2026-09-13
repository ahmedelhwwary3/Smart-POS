using RepositoryLayer.Repositories.BusinessSettings;

namespace ServiceLayer.BusinessSettings;

public class BusinessSettingService : IBusinessSettingService
{
    private readonly IBusinessSettingsRepository _repo;

    public BusinessSettingService(IBusinessSettingsRepository repo)
    {
        _repo = repo;
    }

   
}
