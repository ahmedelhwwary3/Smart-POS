using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Entities;

public partial class Customer:Person
{  
    public ICollection<SuspendedInvoice>SuspendedInvoices { get; set; }=new HashSet<SuspendedInvoice>();
    public ICollection<Invoice> Invoices { get; set; } = new HashSet<Invoice>();
}
