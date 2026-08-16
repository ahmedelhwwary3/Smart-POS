using System;
using System.Collections.Generic;

namespace RepositoryLayer.Entities;

public partial class ReturnedInvoiceItem
{
    public long ItemId { get; set; }

    public long ReturnedInvoiceId { get; set; }

    public long InvoiceItemId { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPriceSnapshot { get; set; }

    public decimal LineTotal { get; set; }
}
