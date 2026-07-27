using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.BusinessSettings
{
    public interface IBusinessSettingsRepository:IRepository<Entities.BusinessSettings>
    {
        Task<TimeOnly> GetGetBusinessDateStartTimeAsync();
    }
}
