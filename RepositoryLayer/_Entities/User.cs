using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer._Entities;
using RepositoryLayer.People.Enums;

namespace RepositoryLayer.Entities;

public partial class User:Person
{ 
    [StringLength(50)]
    [Unicode(false)]
    public string UserName { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string PasswordHash { get; set; } = null!;

    public byte Role { get; set; }

    public long Permissions { get; set; }

    public enPersonStatus Status { get; set; }

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    public virtual ICollection<CashSession> CashSessions { get; set; } = new List<CashSession>(); 
    public virtual ICollection<InventorySession> InventorySessions { get; set; } = new List<InventorySession>();
    public virtual ICollection<QuickAccessGroup> QuickAccessGroups { get; set; } = new List<QuickAccessGroup>();
    public virtual UserPreferences? UserPreferences { get; set; }
}
