using RepositoryLayer._Entities;
using RepositoryLayer.AuditLogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.BusinessSettings
{
    public class BusinessSettingsRepository : Repository<Entities.BusinessSettings>, IBusinessSettingsRepository
    {

        public BusinessSettingsRepository(SmartPOSDbContext context) : base(context)
        {

        } 
    }
}
