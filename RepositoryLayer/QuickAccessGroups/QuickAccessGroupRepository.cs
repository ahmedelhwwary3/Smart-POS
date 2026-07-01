using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.QuickAccessGroups
{
    public class QuickAccessGroupRepository : Repository<QuickAccessGroup>, IQuickAccessGroupRepository
    {

        public QuickAccessGroupRepository(SmartPOSDbContext context) : base(context)
        {

        }


    }
}
