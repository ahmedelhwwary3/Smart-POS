using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Enums;

namespace RepositoryLayer.Entities;

[Index("ProductId", Name = "IX_ProductVariants_ProductId")]
public partial class ProductVariant
{
    [Key]
    public int VariantId { get; set; }

    public int ProductId { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? Barcode { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal SellingPrice { get; set; }

    [NotMapped]
    public decimal Profit => SellingPrice - CostPrice;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal CostPrice { get; set; }

    public bool IsTracked { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal MinimumQuantity { get; set; }

    public enRecordStatus Status { get; set; }

    public virtual ICollection<InventorySessionItem> InventorySessionItems { get; set; } = new List<InventorySessionItem>();
    public virtual ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>(); 
    public virtual Product Product { get; set; } = null!; 
    public virtual ICollection<UserQuickAccessVariant> QuickAccessVariants { get; set; } = new List<UserQuickAccessVariant>();
}
