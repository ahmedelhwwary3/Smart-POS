using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Entities;

[Index("SessionId", Name = "UQ_InventorySessions_Session", IsUnique = true)]
public partial class InventorySession
{
    [Key]
    public int InventorySessionId { get; set; }

    public int SessionId { get; set; }

    public int? ReviewedBy { get; set; }

    public byte Status { get; set; }

    [StringLength(300)]
    public string? Notes { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? FinishedAt { get; set; }

    public DateTime? ReviewedAt { get; set; } 
    public virtual ICollection<InventorySessionItem> InventorySessionItems { get; set; } = new List<InventorySessionItem>(); 
    public virtual User? ReviewedByNavigation { get; set; } 
    public virtual CashSession Session { get; set; } = null!;
}
