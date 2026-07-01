using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Products
{
    public interface IProductRepository:IRepository<Product>
    {
    }
}
