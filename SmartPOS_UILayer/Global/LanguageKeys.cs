using Microsoft.Identity.Client;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Global
{
    public class LanguageKeys
    { 
        
        public const string NotAvailable = nameof(NotAvailable);

        #region ToolTip 

        public const string AddQuickAccessVariantToolTip = nameof(AddQuickAccessVariantToolTip);

        public const string RemoveQuickAccessVariantToolTip = nameof(RemoveQuickAccessVariantToolTip);

        #endregion

        #region MBOX
        public const string InvalidCredentialsCaption = nameof(InvalidCredentialsCaption);
        public const string InvalidCredentialsText = nameof(InvalidCredentialsText);

        public const string InactiveUserCaption = nameof(InactiveUserCaption);
        public const string InactiveUserText = nameof(InactiveUserText);

        public const string PasswordExpiredCaption = nameof(PasswordExpiredCaption);
        public const string PasswordExpiredText = nameof(PasswordExpiredText);

        public const string OpenShiftCaption = nameof(OpenShiftCaption);
        public const string OpenShiftText = nameof(OpenShiftText);
        public const string ExitAppText = nameof(ExitAppText);

        public const string NegativeCashBalanceText = nameof(NegativeCashBalanceText);
        public const string NegativeCashBalanceCaption = nameof(NegativeCashBalanceCaption);

        public const string OpenShiftExistsText = nameof(OpenShiftExistsText); 
        public const string OpenShiftExistsCaption = nameof(OpenShiftExistsCaption);

        public const string InvalidPasswordPatternText = nameof(InvalidPasswordPatternText);
        public const string InvalidPasswordPatternCaption = nameof(InvalidPasswordPatternCaption);

        public const string UserNotFoundText = nameof(UserNotFoundText);
        public const string UserNotFoundCaption = nameof(UserNotFoundCaption);

        public const string PasswordNotChangedText = nameof(PasswordNotChangedText);
        public const string PasswordNotChangedCaption = nameof(PasswordNotChangedCaption);

        public const string PasswordChangedText = nameof(PasswordChangedText);
        public const string PasswordChangedCaption = nameof(PasswordChangedCaption); 

        public const string NotMatchedPasswordsText = nameof(NotMatchedPasswordsText);
        public const string NotMatchedPasswordsCaption = nameof(NotMatchedPasswordsCaption);

        public const string IncorrectPasswordText = nameof(IncorrectPasswordText); 
        public const string IncorrectPasswordCaption = nameof(IncorrectPasswordCaption);

        public const string TransferCashSessionSuccessText =  nameof(TransferCashSessionSuccessText);
        public const string TransferCashSessionSuccessCaption = nameof(TransferCashSessionSuccessCaption); 

        public const string TransferCashSessionFailedText =  nameof(TransferCashSessionFailedText);  
        public const string TransferCashSessionFailedCaption = nameof(TransferCashSessionFailedCaption);

        public const string OpenSessionNotFoundText = nameof(OpenSessionNotFoundText);
        public const string OpenSessionNotFoundCaption = nameof(OpenSessionNotFoundCaption); 
   
        public const string CashierIdNotChangedText = nameof(CashierIdNotChangedText);
        public const string CashierIdNotChangedCaption = nameof(CashierIdNotChangedCaption);

        public const string ForceCloseCashSessionText = nameof(ForceCloseCashSessionText);
        public const string ForceCloseCashSessionCaption = nameof(ForceCloseCashSessionCaption);

        public const string ForceCloseCashSessionSuccessText = nameof(ForceCloseCashSessionSuccessText);
        public const string ForceCloseCashSessionSuccessCaption = nameof(ForceCloseCashSessionSuccessCaption);

        public const string TransferCashSessionCaption = nameof(TransferCashSessionCaption);
        public const string TransferCashSessionText = nameof(TransferCashSessionText);

        public const string SuspendendInvoiceNotFoundText = nameof(SuspendendInvoiceNotFoundText);
        public const string SuspendendInvoiceNotFoundCaption = nameof(SuspendendInvoiceNotFoundCaption);

         
        public const string CategoryActivationStatusChangedText = nameof(CategoryActivationStatusChangedText); 
        public const string CategoryActivationStatusChangeFailedText = nameof(CategoryActivationStatusChangeFailedText); 
        public const string Error = nameof(Error); 
        public const string Success = nameof(Success); 
        public const string CategoryDeleteSuccessText = nameof(CategoryDeleteSuccessText);
        public const string CategoryDeleteFailedText = nameof(CategoryDeleteFailedText); 
        public const string AreYouSureDeleteCategoryTitle = nameof(AreYouSureDeleteCategoryTitle);
        public const string AreYouSureDeleteCategoryText = nameof(AreYouSureDeleteCategoryText); 
        public const string AreYouSureChangeCategoryStatusText = nameof(AreYouSureChangeCategoryStatusText);
        public const string AreYouSureChangeCategoryStatysTitle = nameof(AreYouSureChangeCategoryStatysTitle);


        #endregion

        #region Validation
        public const string PasswordPattern = nameof(PasswordPattern);
        #endregion

        #region frmChangeUserPassword
        public const string CurrentPasswordRequired = nameof(CurrentPasswordRequired);
        public const string NewPasswordRequired = nameof(NewPasswordRequired);
        public const string ConfirmPasswordRequired = nameof(ConfirmPasswordRequired);
        public const string InvalidUserId = nameof(InvalidUserId);
        public const string PasswordLength = nameof(PasswordLength);
        public const string UserNameRequired = nameof(UserNameRequired);
        public const string PasswordRequired = nameof(PasswordRequired);

        #endregion

        #region frmLogin
        public const string Login = nameof(Login);
        public const string UserName = nameof(UserName);
        public const string Password = nameof(Password);
        public const string ShowPassword = nameof(ShowPassword);
        public const string Exit = nameof(Exit);
        public const string LoginSubtitle = nameof(LoginSubtitle);
        #endregion

        #region frmDashboard
        
        public const string SystemOverview = nameof(SystemOverview);
        public const string DashboardStatistics = nameof(DashboardStatistics); 
        public const string CashSession = nameof(CashSession);
        public const string CashSessionDescription = nameof(CashSessionDescription);
        public const string Products = nameof(Products);
        public const string Inventory = nameof(Inventory);
        public const string Categories = nameof(Categories);
        public const string Suppliers = nameof(Suppliers);
        public const string Customers = nameof(Customers);
        public const string Reports = nameof(Reports);
        public const string Users = nameof(Users);
        public const string Settings = nameof(Settings);
        public const string AuditLogs = nameof(AuditLogs); 
        public const string CategoriesSubTitle = nameof(CategoriesSubTitle);  
        public const string SearchByName = nameof(SearchByName);  
        public const string Activate = nameof(Activate);
        public const string Deactivate = nameof(Deactivate);
        public const string Add = nameof(Add);
        public const string Delete = nameof(Delete);
        public const string Edit = nameof(Edit);
        public const string CategoryDetails = nameof(CategoryDetails);  
        public const string Quantity = nameof(Quantity);
        public const string SellingPrice = nameof(SellingPrice);
        public const string Profit = nameof(Profit);

        #endregion

        #region frmLauncher
        public const string Logout = nameof(Logout);
        public const string POSTitle = nameof(POSTitle);
        public const string POSDescription = nameof(POSDescription);
        public const string DashboardDescription = nameof(DashboardDescription);
        public const string DashboardTitle = nameof(DashboardTitle);
        #endregion

        #region frmOpenCashShift 
        public const string OpenCashShiftForm = nameof(OpenCashShiftForm);
        public const string OpenCashShift = nameof(OpenCashShift);
        public const string OpenningBalance = nameof(OpenningBalance);
        public const string OpenShift = nameof(OpenShift);
        #endregion

        #region frmChangePassword
        public const string ChangePasswordForm = nameof(ChangePasswordForm);

        public const string ConfirmPassword = nameof(ConfirmPassword);

        public const string CurrentPassword = nameof(CurrentPassword);

        public const string NewPassword = nameof(NewPassword);

        public const string Close = nameof(Close);

        public const string Save = nameof(Save);
        #endregion

        #region navDashboard

        public const string Cashier = nameof(Cashier);
        public const string Profits = nameof(Profits); 
        public const string Returns = nameof(Returns); 
        public const string Sales = nameof(Sales); 
        public const string Invoices = nameof(Invoices); 
        public const string OpeningCash = nameof(OpeningCash);
        public const string SessionStartedAt = nameof(SessionStartedAt);
        public const string Duration = nameof(Duration); 
        public const string SystemAlerts = nameof(SystemAlerts);

        public const string SystemWarnings = nameof(SystemWarnings);
        public const string LowStockProducts = nameof(LowStockProducts);
        public const string FailedLoginAttempts = nameof(FailedLoginAttempts);
        public const string LicenseRemainingDays = nameof(LicenseRemainingDays);
        public const string InventoryDifference = nameof(InventoryDifference);

        #endregion

        #region navCashSession 
        public const string ResumeShift = nameof(ResumeShift);
        public const string OpenNewShift = nameof(OpenNewShift);
        public const string Status = nameof(Status);
        public const string Actions = nameof(Actions); 
        public const string Open = nameof(Open); 
        public const string Closed = nameof(Closed);
        public const string Value = nameof(Value);
        public const string ChangePercentage = nameof(ChangePercentage);

        #endregion

        #region frmTransferCashSession 

        public const string TransferCashSessionTitle = nameof(TransferCashSessionTitle);
        public const string SelectCashier = nameof(SelectCashier);
        public const string Transfer = nameof(Transfer);
        public const string NewCashier = nameof(NewCashier);
        public const string CurrentCashier = nameof(CurrentCashier);
        public const string ForceClose = nameof(ForceClose);

        #endregion

        #region frmPOS 

        public const string QuickAccess = nameof(QuickAccess); 

        public const string Customer = nameof(Customer);

        public const string Phone = nameof(Phone);

        public const string Name = nameof(Name);   

        public const string DiscountAmount = nameof(DiscountAmount);

        public const string TotalPrice = nameof(TotalPrice);

        public const string SubTotal = nameof(SubTotal);

        public const string DeliveryFee = nameof(DeliveryFee); 

        public const string Payment = nameof(Payment);

        public const string Suspend = nameof(Suspend);

        public const string Reset = nameof(Reset); 

        public const string Address = nameof(Address);

        public const string TotalNumber = nameof(TotalNumber);

        public const string Count = nameof(Count);

        #region dlgSuspendedInvoices

        public const string CustomerName = nameof(CustomerName);
        public const string ItemCount = nameof(ItemCount);
        public const string SuspendendInvoices = nameof(SuspendendInvoices); 
        public const string SuspendedAt = nameof(SuspendedAt);  
        public const string InvoiceDetails = nameof(InvoiceDetails); 
        public const string CompleteInvoice= nameof(CompleteInvoice);
        #endregion

        #endregion
    }
}
