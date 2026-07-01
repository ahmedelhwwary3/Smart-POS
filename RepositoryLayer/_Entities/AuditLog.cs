using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Entities;

namespace RepositoryLayer._Entities;

[Index("CreatedAt", Name = "IX_AuditLogs_Date", AllDescending = true)]
[Index("EntityName", "EntityId", Name = "IX_AuditLogs_Entity")]
[Index("PersonId", Name = "IX_AuditLogs_User")]
public partial class AuditLog
{
    [Key]
    public long AuditId { get; set; }

    public int? PersonId { get; set; }

    public byte Action { get; set; }

    public byte Severity { get; set; }

    [StringLength(100)]
    public string EntityName { get; set; } = null!;

    public long? EntityId { get; set; }

    public string? Details { get; set; }

    public DateTime CreatedAt { get; set; } 

    public virtual User? Person { get; set; }
}
