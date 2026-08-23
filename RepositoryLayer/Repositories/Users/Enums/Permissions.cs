using System;

namespace RepositoryLayer.Repositories.Users.Enums
{
    [Flags]
    public enum enPermissions : long
    {
        None = 0,

        #region Dashboard

        ViewDashboard = 1L << 0, // 1
        ViewProfits = 1L << 1, // 2

        #endregion

        #region POS

        UsePOS = 1L << 2, // 4
        ApplyDiscount = 1L << 3, // 8
        ApplyAdditionalCharge = 1L << 4, // 16

        SuspendInvoice = 1L << 5, // 32
        CancelInvoice = 1L << 6, // 64
        RefundInvoice = 1L << 7, // 128

        OpenCashDrawer = 1L << 8, // 256

        #endregion

        #region Cash Session

        ViewCashSession = 1L << 9, // 512
        OpenShift = 1L << 10, // 1024
        CloseCashSession = 1L << 11, // 2048
        ReviewShifts = 1L << 12, // 4096
        TransferCashSession = 1L << 13, // 8192

        #endregion

        #region Categories

        ViewCategories = 1L << 14,
        CreateCategory = 1L << 15,
        EditCategory = 1L << 16,
        DeleteCategory = 1L << 17,

        #endregion

        #region Products

        ViewProducts = 1L << 18,
        CreateProduct = 1L << 19,
        EditProduct = 1L << 20,
        DeleteProduct = 1L << 21,

        #endregion

        #region Variants

        ViewVariants = 1L << 22,
        CreateVariant = 1L << 23,
        EditVariant = 1L << 24,
        DeleteVariant = 1L << 25,

        #endregion

        #region Customers

        ViewCustomers = 1L << 26,
        CreateCustomer = 1L << 27,
        EditCustomer = 1L << 28,
        DeleteCustomer = 1L << 29,

        #endregion

        #region Users

        ViewUsers = 1L << 30,
        CreateUser = 1L << 31,
        EditUser = 1L << 32,
        DeleteUser = 1L << 33,

        #endregion

        #region Inventory

        ViewInventory = 1L << 34,
        PerformInventory = 1L << 35,
        ReviewInventory = 1L << 36,

        #endregion

        #region Reports

        ViewReports = 1L << 37,
        ExportReports = 1L << 38,
        PrintReports = 1L << 39,

        #endregion

        #region Settings

        ViewSettings = 1L << 40,
        EditSettings = 1L << 41,

        #endregion

        #region System

        ViewAuditLogs = 1L << 42,
        ViewSystemMonitor = 1L << 43,
        ManageLicense = 1L << 44,

        #endregion

        #region Suppliers

        ViewSuppliers = 1L << 45,
        ManageSuppliers = 1L << 46,

        #endregion

        #region Purchases

        ViewPurchases = 1L << 47,
        ManagePurchases = 1L << 48,

        #endregion

        All = ~0L
    }
}