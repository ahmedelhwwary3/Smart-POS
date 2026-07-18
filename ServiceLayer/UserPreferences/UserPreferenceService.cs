using RepositoryLayer.Repositories.UserPreferences;

namespace ServiceLayer.UserPreferences;

public class UserPreferenceService : IUserPreferenceService
{
    private readonly IUserPreferencesRepository _repo;

    public UserPreferenceService(IUserPreferencesRepository repo)
    {
        _repo = repo;
    }
}
