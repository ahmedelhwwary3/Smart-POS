using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.ProductVariants
{
    public class ProductVariantRepository : Repository<ProductVariant>, IProductVariantRepository
    {

        public ProductVariantRepository(SmartPOSDbContext context) : base(context)
        {

        }


    }
}
