using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Customers
{
    public interface ICustomerRepository:IRepository<Customer>
    {
        Task<Customer?> GetOldCustomerOrDefaultByPhoneAsync(string phone);
    }
}
