using RepositoryLayer._Entities;
using RepositoryLayer.AuditLogs;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.InventorySessions
{
    public class InventorySessionRepository : Repository<InventorySession>, IInventorySessionRepository
    {

        public InventorySessionRepository(SmartPOSDbContext context) : base(context)
        {

        }


    }
}
