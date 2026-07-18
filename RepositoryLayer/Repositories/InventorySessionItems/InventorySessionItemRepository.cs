using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.InventorySessionItems
{
    public class InventorySessionItemRepository : Repository<InventorySessionItem>, IInventorySessionItemRepository
    {

        public InventorySessionItemRepository(SmartPOSDbContext context) : base(context)
        {

        }


    }
}
