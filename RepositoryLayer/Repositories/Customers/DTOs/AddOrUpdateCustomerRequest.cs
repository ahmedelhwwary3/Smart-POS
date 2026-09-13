using Azure.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Customers.DTOs
{
    public class AddOrUpdateCustomerRequest
    {
        public string FullNameSnapshot { get; set; }
        public string PhoneSnapshot { get; set; }
        public string AddressSnapshot { get; set; } 
    }
}
