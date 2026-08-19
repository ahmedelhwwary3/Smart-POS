using RepositoryLayer.Repositories.Invoices.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Global.Helpers
{
    public static class LicenseHelper
    { 
        public static int GetRemainingDays()
        {
            DateTime licenseExpiryDate= DateTime.UtcNow.AddDays(5);// Replace this with the actual license expiry date retrieval logic
            var remainingDays = (licenseExpiryDate - DateTime.UtcNow).Days;
            return remainingDays;
        }
    }
}
