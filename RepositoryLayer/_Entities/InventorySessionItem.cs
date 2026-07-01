using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Entities;

[Index("InventorySessionId", Name = "IX_InventoryItems_Session")]
public partial class InventorySessionItem
{
    [Key]
    public int ItemId { get; set; }

    public int InventorySessionId { get; set; }

    public int VariantId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal SystemQuantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal ActualQuantity { get; set; }

    [StringLength(200)]
    public string? Notes { get; set; } 
    public virtual InventorySession InventorySession { get; set; } = null!; 
    public virtual ProductVariant Variant { get; set; } = null!;
}
