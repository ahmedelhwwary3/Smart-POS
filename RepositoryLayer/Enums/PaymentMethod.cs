using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Enums
{
    public enum enPaymentMethod : byte
    {
        Cash = 0,
        Card = 1,
        Wallet = 2,
        BankTransfer = 3
    }

}
