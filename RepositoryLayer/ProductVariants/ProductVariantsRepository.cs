using RepositoryLayer._Entities;
using RepositoryLayer.AuditLogs;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.ProductVariants
{
    public class ProductVariantsRepository : Repository<ProductVariant>, IProductVariantsRepository
    {

        public ProductVariantsRepository(SmartPOSDbContext context) : base(context)
        {

        }


    }
}
