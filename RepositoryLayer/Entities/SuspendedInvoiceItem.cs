using System;
using System.Collections.Generic;

namespace RepositoryLayer.Entities;

public partial class SuspendedInvoiceItem
{
    public long ItemId { get; set; }

    public long SuspendedInvoiceId { get; set; }
    public virtual SuspendedInvoice SuspendedInvoice { get; set; }

    public int VariantId { get; set; } 
    public virtual ProductVariant Variant { get; set; }

    public string ProductNameSnapshot { get; set; } = null!;

    public string VariantNameSnapshot { get; set; } = null!;

    public decimal UnitPriceSnapshot { get; set; }

    public decimal Quantity { get; set; }
}
