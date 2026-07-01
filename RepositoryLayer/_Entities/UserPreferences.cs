using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Entities;

[Table("UserPreferences")]
public partial class UserPreferences
{
    [Key]
    public int PersonId { get; set; }

    public byte Language { get; set; }

    public byte Theme { get; set; }

    public byte FontSize { get; set; } 

    public virtual User Person { get; set; } = null!;
}
