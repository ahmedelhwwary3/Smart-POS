using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.CashSessions.Enums
{
    public enum enTransferCashSessionStatus
    {
        InvalidCashierId=0,

        OpenSessionNotFound = 1,

        Succeeded = 2,

        CashierIdNotChanged=4,
    }
}
