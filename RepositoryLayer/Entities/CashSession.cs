using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Repositories.CashSessions.Enums;

namespace RepositoryLayer.Entities;

[Index("UserId", "Status", Name = "IX_CashSessions_User_Status")]
public partial class CashSession
{
    [Key]
    public int SessionId { get; set; }

    public int UserId { get; set; }

    public DateOnly BusinessDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal OpeningCash { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? CashierClosingCash { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? ManagerClosingCash { get; set; } 
    public enCashSessionStatus Status { get; set; }

    public DateTime OpenedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ReviewedByUserId { get; set; } 
    public virtual ICollection<SuspendedInvoice> SuspendedInvoices {  get; set; } = new HashSet<SuspendedInvoice>();
    public virtual ICollection<InvoiceNumberCounter> InvoiceNumberCounters { get; set; } = new HashSet<InvoiceNumberCounter>();
    public virtual InventorySession? InventorySession { get; set; } 
    public virtual ICollection<Invoice> Invoices { get; set; } = new HashSet<Invoice>(); 
    public virtual User User { get; set; } = null!; 
    public virtual User? ReviewedByUser { get; set; }
}
