using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.Suppliers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Customers
{
    public class SupplierRepository : Repository<Supplier>,ISupplierRepository
    {

        public SupplierRepository(SmartPOSDbContext context) : base(context) { }


    }
}
