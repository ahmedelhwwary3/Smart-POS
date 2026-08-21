using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.CashSessions.DTOs
{
    public class CashierLookUpResponse
    {
        public string FullName { get; set; }
        public int CashierId { get; set; }
    }
}
