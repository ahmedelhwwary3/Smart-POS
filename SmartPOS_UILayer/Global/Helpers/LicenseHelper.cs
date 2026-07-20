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
        public static DashboardLicenseAlert Test01 = new DashboardLicenseAlert
        {
            ExpirationDate = DateTime.UtcNow.AddDays(-1)
        };
    }
}
