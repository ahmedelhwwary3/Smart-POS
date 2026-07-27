using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Enums;

namespace RepositoryLayer.Entities;

[Index("DisplayOrder", Name = "IX_Categories_DisplayOrder")]
public partial class Category
{
    [Key]
    public int CategoryId { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    public short DisplayOrder { get; set; }

    public enRecordStatus Status { get; set; } 
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
