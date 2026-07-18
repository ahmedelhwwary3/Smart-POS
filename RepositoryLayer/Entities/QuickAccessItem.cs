using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Entities;

[Index("GroupId", "VariantId", Name = "UQ_QuickAccessItems_Group_Variant", IsUnique = true)]
public partial class QuickAccessItem
{
    [Key]
    public int ItemId { get; set; }

    public int GroupId { get; set; }

    public int VariantId { get; set; }

    public short DisplayOrder { get; set; } 
    public virtual QuickAccessGroup Group { get; set; } = null!; 
    public virtual ProductVariant Variant { get; set; } = null!;
}
