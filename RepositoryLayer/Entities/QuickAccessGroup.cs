using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Entities;

[Index("PersonId", "Name", Name = "UQ_QuickAccessGroups_User_Name", IsUnique = true)]
public partial class QuickAccessGroup
{
    [Key]
    public int GroupId { get; set; }

    public int PersonId { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    public short DisplayOrder { get; set; } 
    public virtual User Person { get; set; } = null!; 
    public virtual ICollection<QuickAccessItem> QuickAccessItems { get; set; } = new List<QuickAccessItem>();
}
