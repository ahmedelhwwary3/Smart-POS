using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.BusinessSettings
{
    public class BusinessSettingsRepository : Repository<Entities.BusinessSettings>, IBusinessSettingsRepository
    {

        public BusinessSettingsRepository(SmartPOSDbContext context) : base(context)
        {

        }

        public async Task<TimeOnly> GetGetBusinessDateStartTimeAsync()
        {
            return await Context.BusinessSettings
                .Select(s => s.BusinessDayStartTime)
                .SingleAsync();
        }
    }
}
