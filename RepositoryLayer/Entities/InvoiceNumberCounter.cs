using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Entities
{
    public class InvoiceNumberCounter
    {
        public int Id { get; set; } 
        public int SessionId {  get; set; }
        public virtual CashSession Session { get; set; }
        public int LastNumber { get; set; }

    }
}
