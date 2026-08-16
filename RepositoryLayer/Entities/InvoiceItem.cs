using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Entities;

[Index("InvoiceId", Name = "IX_InvoiceItems_InvoiceId")]
public partial class InvoiceItem
{
    [Key]
    public long ItemId { get; set; }

    public long InvoiceId { get; set; }

    public int VariantId { get; set; }

    [StringLength(150)]
    public string ProductNameSnapshot { get; set; } = null!;

    [StringLength(100)]
    public string VariantNameSnapshot { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnitPriceSnapshot { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnitCostSnapshot { get; set; }

    [NotMapped]
    public decimal UnitProfitSnapshot => UnitPriceSnapshot - UnitCostSnapshot;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal LineTotal { get; set; } // for discounted items
    public virtual Invoice Invoice { get; set; } = null!; 
    public virtual ProductVariant Variant { get; set; } = null!;
}
