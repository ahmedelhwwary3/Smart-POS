using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Entities;

[Table("BusinessSettings")]
public partial class BusinessSettings
{
    [Key]
    public byte SettingsId { get; set; }

    [StringLength(150)]
    public string CompanyName { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [StringLength(300)]
    public string? Address { get; set; } 

    public byte Currency { get; set; }

    public bool EnableDiscounts { get; set; }

    public bool EnableReturns { get; set; }

    public bool AutoPrintInvoice { get; set; }

    public bool PrintCustomerReceipt { get; set; }

    public bool PrintInternalReceipt { get; set; }

    public byte MaxSuspendedInvoices { get; set; }

    public byte MaxLoginAttempts { get; set; } 

    [Column(TypeName = "decimal(5, 2)")]
    public decimal MaxCashSessionOpeningBalance { get; set; }

    public short? PasswordExpirationDays { get; set; }

    public TimeOnly BusinessDayStartTime { get; set; }
}
