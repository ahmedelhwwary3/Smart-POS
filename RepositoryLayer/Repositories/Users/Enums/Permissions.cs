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

        #endregion

        #region POS

        UsePOS = 1L << 1, // 2

        ApplyDiscount = 1L << 2,
        ApplyAdditionalCharge = 1L << 3,

        SuspendInvoice = 1L << 4,
        CancelInvoice = 1L << 5,
        RefundInvoice = 1L << 6,

        OpenCashDrawer = 1L << 7,

        #endregion

        #region Cash Session

        ViewCashSession = 1L << 8,
        OpenShift = 1L << 9,
        CloseShift = 1L << 10,
        ReviewShifts = 1L << 11,

        #endregion

        #region Categories

        ViewCategories = 1L << 12,
        CreateCategory = 1L << 13,
        EditCategory = 1L << 14,
        DeleteCategory = 1L << 15,

        #endregion

        #region Products

        ViewProducts = 1L << 16,
        CreateProduct = 1L << 17,
        EditProduct = 1L << 18,
        DeleteProduct = 1L << 19,

        #endregion

        #region Variants

        ViewVariants = 1L << 20,
        CreateVariant = 1L << 21,
        EditVariant = 1L << 22,
        DeleteVariant = 1L << 23,

        #endregion

        #region Customers

        ViewCustomers = 1L << 24,
        CreateCustomer = 1L << 25,
        EditCustomer = 1L << 26,
        DeleteCustomer = 1L << 27,

        #endregion

        #region Users

        ViewUsers = 1L << 28,
        CreateUser = 1L << 29,
        EditUser = 1L << 30,
        DeleteUser = 1L << 31,

        #endregion

        #region Inventory

        ViewInventory = 1L << 32,
        PerformInventory = 1L << 33,
        ReviewInventory = 1L << 34,

        #endregion

        #region Reports

        ViewReports = 1L << 35,
        ExportReports = 1L << 36,
        PrintReports = 1L << 37,

        #endregion

        #region Settings

        ViewSettings = 1L << 38,
        EditSettings = 1L << 39,

        #endregion

        #region System

        ViewAuditLogs = 1L << 40,
        ViewSystemMonitor = 1L << 41,
        ManageLicense = 1L << 42,

        #endregion

        #region Suppliers

        ViewSuppliers = 1L << 43,
        ManageSuppliers = 1L << 44,

        #endregion

        #region Purchases

        ViewPurchases = 1L << 45,
        ManagePurchases = 1L << 46,

        #endregion

        All = ~0L
    }
}
