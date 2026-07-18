using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RepositoryLayer.Repositories.AuditLogs.Enums;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Entities;

[Index("CreatedAt", Name = "IX_AuditLogs_CreateDate", AllDescending = true)]
[Index("ReviewedByUserId", Name = "IX_AuditLogs_ReviewedByUser")]
[Index("CreatedByUserId", Name = "IX_AuditLogs_CreatedByUser")]
//[Index("PersonId", Name = "IX_AuditLogs_User")]
public partial class AuditLog
{
    [Key]
    public long AuditId { get; set; } 

    public enAuditLogAction  Action { get; set; }

    public enAuditLogSeverity Severity { get; set; }
 
    public virtual User? ReviewedByUser { get; set; }
    public int? ReviewedByUserId { get; set; }

    public virtual User? CreatedByUser { get; set; }  
    public int CreatedByUserId { get; set; }


    [StringLength(100)]
    public string EntityName { get; set; } = null!;

    public long? EntityId { get; set; }

    public string? Details { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; } = DateTime.UtcNow; 


}
