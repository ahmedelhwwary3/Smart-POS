using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Enums;

namespace RepositoryLayer.Entities; 
public partial class Category
{
    [Key]
    public int CategoryId { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;  
    public enRecordStatus Status { get; set; } 
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
