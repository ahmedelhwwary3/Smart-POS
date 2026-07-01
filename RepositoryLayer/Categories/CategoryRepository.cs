using RepositoryLayer._Entities;
using RepositoryLayer.AuditLogs;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Categories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {

        public CategoryRepository(SmartPOSDbContext context) : base(context)
        {

        }

    }
}