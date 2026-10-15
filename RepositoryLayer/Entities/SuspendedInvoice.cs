using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace RepositoryLayer.Entities;

public partial class SuspendedInvoice
{
    public int SuspendedInvoiceId { get; set; }

    [ForeignKey(nameof(SessionId))]
    public int SessionId { get; set; } 
    public virtual CashSession CashSession { get; set; } 
    public int? CustomerId { get; set; } = null; 
    public virtual Customer Customer { get; set; } = null;

    public DateOnly BusinessDate { get; set; }

    public int UserId { get; set; }

    public virtual User User { get; set; }

    public string? CustomerNameSnapshot { get; set; }

    public string? CustomerPhoneSnapshot { get; set; }

    public string? CustomerAddressSnapshot { get; set; }

    public decimal SubTotal { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal? DeliveryFee { get; set; }

    public decimal Total { get; set; }

    public DateTime SuspendedAt { get; set; }

    public DateTime LastModifiedAt { get; set; }

    public ICollection<SuspendedInvoiceItem> SuspendedInvoiceItems { get; set; } = new HashSet<SuspendedInvoiceItem>() { };
}
