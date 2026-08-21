using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.CashSessions.DTOs
{
    public class GetTransferCashSessionDetailsResponse
    {
        public string CashierFullName { get; set; }
        public List<CashierLookUpResponse> Cashiers { get; set; }
    }
}
