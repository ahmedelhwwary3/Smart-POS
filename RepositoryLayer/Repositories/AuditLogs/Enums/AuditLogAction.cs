using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.AuditLogs.Enums
{
    public enum enAuditLogAction : byte
    {
        // Authentication
        Login = 1,
        Logout = 2,
        LoginFailed = 3,

        // User
        UserCreated = 10,
        UserUpdated = 11,
        UserDeleted = 12,

        // Inventory
        ProductCreated = 20,
        ProductUpdated = 21,
        ProductDeleted = 22,
        StockAdjusted = 23,
        LowStockDetected = 24, 
        InventoryDifference=25,

        // Sales
        InvoiceCreated = 30,
        InvoiceUpdated = 31,
        InvoiceCancelled = 32,
        DiscountApplied = 33,

        // System
        BackupCreated = 40,
        RestoreCompleted = 41,
        LicenseExpiring = 42,
        LicenseExpired = 43,

        // Security
        PermissionDenied = 50,
        UnauthorizedAccess = 51,


    }
}
