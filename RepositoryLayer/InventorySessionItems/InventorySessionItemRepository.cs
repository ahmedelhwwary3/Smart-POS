using RepositoryLayer._Entities;
using RepositoryLayer.AuditLogs;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.InventorySessionItems
{
    public class InventorySessionItemRepository : Repository<InventorySessionItem>, IInventorySessionItemRepository
    {

        public InventorySessionItemRepository(SmartPOSDbContext context) : base(context)
        {

        }


    }
}
