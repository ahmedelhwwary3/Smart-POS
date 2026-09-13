using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.Customers.DTOs;
using RepositoryLayer.Repositories.Customers.Enums;
using RepositoryLayer.Repositories.Customers.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.Customers
{
    public interface ICustomerService
    {
        Task<AddOrUpdateCustomerResult> AddOrUpdateCustomerAsync(AddOrUpdateCustomerRequest request);
    }
}
