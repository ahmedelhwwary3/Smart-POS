using Azure.Core;
using RepositoryLayer.Entities;
using RepositoryLayer.Repositories.Customers;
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
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repo;
        public CustomerService(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public async Task<AddOrUpdateCustomerResult> AddOrUpdateCustomerAsync(AddOrUpdateCustomerRequest request)
        {
            if (string.IsNullOrEmpty(request.FullNameSnapshot.Trim()))
            {
                return new AddOrUpdateCustomerResult(enAddOrUpdateCustomerStatus.Empty,null);
            }
            Customer? oldCustomer = await _repo
            .GetOldCustomerOrDefaultByPhoneAsync(request.PhoneSnapshot); 

            if (oldCustomer == null)
            {
                var newCustomer = new Customer
                {
                    FullName = request?.FullNameSnapshot,
                    Phone = request?.PhoneSnapshot,
                    Address = request?.AddressSnapshot
                };
                await _repo.AddAsync(newCustomer);
                await _repo.SaveChangesAsync();
                return new AddOrUpdateCustomerResult(
                    enAddOrUpdateCustomerStatus.Added,newCustomer.Id);
            }

            oldCustomer.Address = request?.AddressSnapshot;
            oldCustomer.FullName = request?.FullNameSnapshot;
            await _repo.SaveChangesAsync();
            return new AddOrUpdateCustomerResult(
                enAddOrUpdateCustomerStatus.Updated,oldCustomer.Id);
        }
    }
}
