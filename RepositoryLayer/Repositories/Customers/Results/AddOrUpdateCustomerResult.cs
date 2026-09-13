using RepositoryLayer.Repositories.Customers.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Customers.Results
{
    public class AddOrUpdateCustomerResult
    {
        public enAddOrUpdateCustomerStatus Status {  get; set; }
        public int? CustomerId { get; set; }

        public AddOrUpdateCustomerResult(enAddOrUpdateCustomerStatus status,int? customerId=null)
        {
            this.Status = status;
            this.CustomerId = customerId;
        }
    }
}
