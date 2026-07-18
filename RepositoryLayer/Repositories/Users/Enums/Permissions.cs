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

        ViewDashboard = 1L << 0,

        #endregion

        #region POS

        UsePOS = 1L << 1,
        ApplyDiscount = 1L << 2,
        ApplyAdditionalCharge = 1L << 3,
        SuspendInvoice = 1L << 4,
        CancelInvoice = 1L << 5,
        RefundInvoice = 1L << 6,
        PrintInvoice = 1L << 7,
        OpenCashDrawer = 1L << 8,

        #endregion

        #region Categories

        ViewCategories = 1L << 9,
        CreateCategory = 1L << 10,
        EditCategory = 1L << 11,
        DeleteCategory = 1L << 12,

        #endregion

        #region Products

        ViewProducts = 1L << 13,
        CreateProduct = 1L << 14,
        EditProduct = 1L << 15,
        DeleteProduct = 1L << 16,

        #endregion

        #region Customers

        ViewCustomers = 1L << 17,
        CreateCustomer = 1L << 18,
        EditCustomer = 1L << 19,
        DeleteCustomer = 1L << 20,

        #endregion

        #region Users

        ViewUsers = 1L << 21,
        CreateUser = 1L << 22,
        EditUser = 1L << 23,
        DeleteUser = 1L << 24,

        #endregion

        #region Inventory

        ViewInventory = 1L << 25,
        PerformInventory = 1L << 26,
        ReviewInventory = 1L << 27,

        #endregion

        #region Shifts

        OpenShift = 1L << 28,
        CloseShift = 1L << 29,
        ReviewShifts = 1L << 30,

        #endregion

        #region Reports

        ViewReports = 1L << 31,
        ExportReports = 1L << 32,
        PrintReports = 1L << 33,

        #endregion

        #region Settings

        ViewSettings = 1L << 34,
        EditSettings = 1L << 35,

        #endregion

        #region System

        ViewAuditLogs = 1L << 36,
        ViewSystemMonitor = 1L << 37,
        ManageLicense = 1L << 38,

        #endregion

        #region Future

        ViewSuppliers = 1L << 39,
        ManageSuppliers = 1L << 40,

        ViewPurchases = 1L << 41,
        ManagePurchases = 1L << 42,

        #endregion

        All = ~0L
    }
}
