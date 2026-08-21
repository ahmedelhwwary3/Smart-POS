using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        ViewCashSession = 1L << 9,
        OpenShift = 1L << 10,
        CloseShift = 1L << 11,
        ReviewShifts = 1L << 12,

        #endregion

        #region Categories

        ViewCategories = 1L << 13,
        CreateCategory = 1L << 14,
        EditCategory = 1L << 15,
        DeleteCategory = 1L << 16,

        #endregion

        #region Products

        ViewProducts = 1L << 17,
        CreateProduct = 1L << 18,
        EditProduct = 1L << 19,
        DeleteProduct = 1L << 20,

        #endregion

        #region Variants

        ViewVariants = 1L << 21,
        CreateVariant = 1L << 22,
        EditVariant = 1L << 23,
        DeleteVariant = 1L << 24,

        #endregion

        #region Customers

        ViewCustomers = 1L << 25,
        CreateCustomer = 1L << 26,
        EditCustomer = 1L << 27,
        DeleteCustomer = 1L << 28,

        #endregion

        #region Users

        ViewUsers = 1L << 29,
        CreateUser = 1L << 30,
        EditUser = 1L << 31,
        DeleteUser = 1L << 32,

        #endregion

        #region Inventory

        ViewInventory = 1L << 33,
        PerformInventory = 1L << 34,
        ReviewInventory = 1L << 35,

        #endregion

        #region Reports

        ViewReports = 1L << 36,
        ExportReports = 1L << 37,
        PrintReports = 1L << 38,

        #endregion

        #region Settings

        ViewSettings = 1L << 39,
        EditSettings = 1L << 40,

        #endregion

        #region System

        ViewAuditLogs = 1L << 41,
        ViewSystemMonitor = 1L << 42,
        ManageLicense = 1L << 43,

        #endregion

        #region Suppliers

        ViewSuppliers = 1L << 44,
        ManageSuppliers = 1L << 45,

        #endregion

        #region Purchases

        ViewPurchases = 1L << 46,
        ManagePurchases = 1L << 47,

        #endregion

        All = ~0L
    }
}
