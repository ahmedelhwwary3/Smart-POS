using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Enums;

namespace RepositoryLayer.Entities;

[Index("DisplayOrder", Name = "IX_Products_DisplayOrder")]
public partial class Product
{
    [Key]
    public int ProductId { get; set; }

    public int CategoryId { get; set; }

    [StringLength(150)]
    public string Name { get; set; } = null!;

    public short DisplayOrder { get; set; }

    public enRecordStatus Status { get; set; } 
    public virtual Category Category { get; set; } = null!; 
    public virtual ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();
}
