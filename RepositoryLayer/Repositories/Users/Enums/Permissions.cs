using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Users.Enums
{
    [Flags] // collection of values 
    public enum enPermissions : long
    {
        None = 0,

        #region Dashboard

        ViewDashboard = 1L << 0, //1

        #endregion

        #region POS

        UsePOS = 1L << 1, //2

        ApplyDiscount = 1L << 2,
        ApplyAdditionalCharge = 1L << 3,

        SuspendInvoice = 1L << 4,
        CancelInvoice = 1L << 5,
        RefundInvoice = 1L << 6,

        OpenCashDrawer = 1L << 7,

        #endregion

        #region Categories

        ViewCategories = 1L << 8,
        CreateCategory = 1L << 9,
        EditCategory = 1L << 10,
        DeleteCategory = 1L << 11,

        #endregion

        #region Products

        ViewProducts = 1L << 12,
        CreateProduct = 1L << 13,
        EditProduct = 1L << 14,
        DeleteProduct = 1L << 15,

        #endregion

        #region Variants

        ViewVariants = 1L << 16,
        CreateVariant = 1L << 17,
        EditVariant = 1L << 18,
        DeleteVariant = 1L << 19,

        #endregion

        #region Customers

        ViewCustomers = 1L << 20,
        CreateCustomer = 1L << 21,
        EditCustomer = 1L << 22,
        DeleteCustomer = 1L << 23,

        #endregion

        #region Users

        ViewUsers = 1L << 24,
        CreateUser = 1L << 25,
        EditUser = 1L << 26,
        DeleteUser = 1L << 27,

        #endregion

        #region Inventory

        ViewInventory = 1L << 28,
        PerformInventory = 1L << 29,
        ReviewInventory = 1L << 30,

        #endregion

        #region Shifts

        OpenShift = 1L << 31,
        CloseShift = 1L << 32,
        ReviewShifts = 1L << 33,

        #endregion

        #region Reports

        ViewReports = 1L << 34,
        ExportReports = 1L << 35,
        PrintReports = 1L << 36,

        #endregion

        #region Settings

        ViewSettings = 1L << 37,
        EditSettings = 1L << 38,

        #endregion

        #region System

        ViewAuditLogs = 1L << 39,
        ViewSystemMonitor = 1L << 40,
        ManageLicense = 1L << 41,

        #endregion

        #region Future

        ViewSuppliers = 1L << 42,
        ManageSuppliers = 1L << 43,

        ViewPurchases = 1L << 44,
        ManagePurchases = 1L << 45,

        #endregion

        All = ~0L // -1
    }
}
