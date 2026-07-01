using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Entities;

[Index("PersonId", "Status", Name = "IX_CashSessions_User_Status")]
public partial class CashSession
{
    [Key]
    public int SessionId { get; set; }

    public int PersonId { get; set; }

    public DateOnly BusinessDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal OpeningCash { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CashierClosingCash { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ManagerClosingCash { get; set; }

    public byte Status { get; set; }

    public DateTime OpenedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ReviewedBy { get; set; } 
    public virtual InventorySession? InventorySession { get; set; } 
    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>(); 
    public virtual User Person { get; set; } = null!; 
    public virtual User? ReviewedByNavigation { get; set; }
}
