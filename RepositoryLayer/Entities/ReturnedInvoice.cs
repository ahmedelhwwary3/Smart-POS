using System;
using System.Collections.Generic;

namespace RepositoryLayer.Entities;

public partial class ReturnedInvoice
{
    public long ReturnedInvoiceId { get; set; }

    public long InvoiceId { get; set; }

    public int UserId { get; set; }

    public DateTime ReturnDate { get; set; }

    public string? Reason { get; set; }

    public decimal TotalAmount { get; set; }

    public byte Status { get; set; }
}
