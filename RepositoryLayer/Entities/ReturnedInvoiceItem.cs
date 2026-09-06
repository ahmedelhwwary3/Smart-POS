using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace RepositoryLayer.Entities;

public partial class ReturnedInvoiceItem
{
    public long ItemId { get; set; }

    public long ReturnedInvoiceId { get; set; }
    public ReturnedInvoice ReturnedInvoice { get; set; } = null!;

    public long InvoiceItemId { get; set; }
    public InvoiceItem InvoiceItem { get; set; } = null!;

    public decimal Quantity { get; set; }

    public decimal UnitPriceSnapshot { get; set; }

    [NotMapped]
    public decimal LineTotal => Quantity * UnitPriceSnapshot;
}
