using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.QuickAccessItems
{
    public class QuickAccessItemRepository : Repository<QuickAccessItem>, IQuickAccessItemRepository
    {

        public QuickAccessItemRepository(SmartPOSDbContext context) : base(context)
        {

        }


    }
}
