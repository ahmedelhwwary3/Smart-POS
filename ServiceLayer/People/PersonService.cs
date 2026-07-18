using RepositoryLayer.Repositories.People;

namespace ServiceLayer.People;

public class PersonService : IPersonService
{
    private readonly IPersonRepository _repo;

    public PersonService(IPersonRepository repo)
    {
        _repo = repo;
    }
}
