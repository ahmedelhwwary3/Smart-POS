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
        public DateOnly CounterDate { get; set; }
        public int CounterValue { get; set; }

    }
}
