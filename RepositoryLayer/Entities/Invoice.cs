using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Enums;

namespace RepositoryLayer.Entities;

[Index("SessionId", Name = "IX_Invoices_SessionId")]
[Index("BusinessDate", "InvoiceNumber", Name = "UQ_Invoices_BusinessDate_InvoiceNumber", IsUnique = true)]
public partial class Invoice
{
    [Key]
    public long InvoiceId { get; set; }

    public int SessionId { get; set; }

    public int InvoiceNumber { get; set; }

    public DateOnly BusinessDate { get; set; }

    public int UserId { get; set; }

    public int? CustomerId { get; set; }
      
    public virtual Customer? Customer { get; set; }
     
    [StringLength(100)]
    public string? CustomerNameSnapshot { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? CustomerPhoneSnapshot { get; set; }

    [StringLength(300)]
    public string? CustomerAddressSnapshot { get; set; }

    public enPaymentMethod PaymentMethod { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal SubTotal { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? DiscountAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? DeliveryFee { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Total { get; set; }

    public enRecordStatus Status { get; set; }

    [InverseProperty("Invoice")]
    public virtual ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>(); 
    public virtual User User { get; set; }
    public virtual CashSession Session { get; set; } = null!;
}
