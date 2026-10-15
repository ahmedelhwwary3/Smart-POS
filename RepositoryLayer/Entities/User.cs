using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Enums;
using RepositoryLayer.Repositories.Users.Enums;

namespace RepositoryLayer.Entities;

public partial class User:Person
{ 
    [StringLength(50)]
    [Unicode(false)]
    public string UserName { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string PasswordHash { get; set; } = null!;

    public DateTime PasswordChangedAt { get; set; }

    public enRole Role { get; set; }

    public enPermissions Permissions { get; set; }

    public enRecordStatus Status { get; set; }

    public virtual ICollection<AuditLog> CreatedAuditLogs { get; set; } = new List<AuditLog>(); 
    public virtual ICollection<AuditLog> ReviewedAuditLogs { get; set; } = new List<AuditLog>();
    public virtual ICollection<CashSession> CashSessions { get; set; } = new List<CashSession>();
    public virtual ICollection<SuspendedInvoice> SuspendedInvoices { get; set; } = new List<SuspendedInvoice>();
    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public virtual ICollection<UserQuickAccessVariant> QuickAccessItems { get; set; } = new HashSet<UserQuickAccessVariant>(); 
    public virtual ICollection<InventorySession> InventorySessions { get; set; } = new List<InventorySession>(); 
    public virtual UserPreferences? UserPreferences { get; set; }
}
