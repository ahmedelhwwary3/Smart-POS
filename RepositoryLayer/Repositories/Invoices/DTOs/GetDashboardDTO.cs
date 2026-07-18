using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.DTOs
{
    public class GetDashboardDTO
    {
        public DashboardTodayStatistics Statistics { get; set; }

        public List<DashboardAlertItem> Alerts { get; set; } 
    }
}
