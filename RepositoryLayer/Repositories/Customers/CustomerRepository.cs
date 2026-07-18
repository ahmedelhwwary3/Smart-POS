using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Customers
{
    public class CustomerRepository:Repository<Customer>,ICustomerRepository
    {

        public CustomerRepository(SmartPOSDbContext context) : base(context) { }


    }
}
