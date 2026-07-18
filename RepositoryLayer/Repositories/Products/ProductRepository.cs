using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Products
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {

        public ProductRepository(SmartPOSDbContext context) : base(context)
        {

        }


    }
}
