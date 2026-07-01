using RepositoryLayer._Entities;
using RepositoryLayer.AuditLogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.UserPreferences
{
    public class UserPreferencesRepository : Repository<Entities.UserPreferences>, IUserPreferencesRepository
    {

        public UserPreferencesRepository(SmartPOSDbContext context) : base(context)
        {

        }


    }
}
