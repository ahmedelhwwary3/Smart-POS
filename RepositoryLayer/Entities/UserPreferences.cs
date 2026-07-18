using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Repositories.UserPreferences.Enums;

namespace RepositoryLayer.Entities;

[Table("UserPreferences")]
public partial class UserPreferences
{
    [Key]
    public int UserId { get; set; }

    public enLanguage Language { get; set; }

    public enTheme Theme { get; set; } 

    public virtual User Person { get; set; } = null!;
}
