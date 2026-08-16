/*==============================================================================
    Smart Secure POS
    Version : 1.0
    Module  : Database Initialization
==============================================================================*/

CREATE DATABASE SmartPOSDb;
GO

USE SmartPOSDb;
GO

/*==============================================================================
    TABLE: People

    Description:
    Stores all People in the system.

    Examples:
        - Customers
        - Users

    Notes:
        - Users are implemented using TPT.
        - Customers use People directly (no Customer table).
==============================================================================*/

/*==============================================================================
    TABLE: People

    Description:
    Base table for all persons.

==============================================================================*/

CREATE TABLE People
(
    Id INT IDENTITY(1,1),

    FullName NVARCHAR(100) NOT NULL,

    Phone VARCHAR(20) NOT NULL,

    Address NVARCHAR(300) NULL, 

    CONSTRAINT PK_People
        PRIMARY KEY (Id)
);
GO

CREATE UNIQUE INDEX UQ_People_Phone
ON People (Phone)
WHERE Phone IS NOT NULL;
GO

/*==============================================================*/
/* Index: Customer Full Name                                    */
/*==============================================================*/
CREATE INDEX IX_People_FullName
ON People (FullName ASC);
GO


/*==============================================================================
    TABLE: Users

    Description:
    System users.

    Inheritance:
        People ---> Users (TPT)

==============================================================================*/

CREATE TABLE Users
(
    Id INT,

    UserName VARCHAR(50) NOT NULL,

    PasswordHash VARCHAR(255) NOT NULL,

    PasswordChangedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

    Role TINYINT NOT NULL,

    Permissions BIGINT NOT NULL,

    Status TINYINT NOT NULL,

    CONSTRAINT PK_Users
        PRIMARY KEY (Id),

    CONSTRAINT FK_Users_People
        FOREIGN KEY (Id)
        REFERENCES People(Id), 

    CONSTRAINT CK_Users_Role
        CHECK (Role IN (1,2,3)),

    CONSTRAINT CK_Users_Status
        CHECK (Status IN (1,2,3))
);
GO

/*------------------------------------------------------------------------------
    Unique Username
------------------------------------------------------------------------------*/

CREATE UNIQUE INDEX UQ_Users_UserName
ON Users(UserName)
WHERE Status <> 3;
GO



/*==============================================================*/
/* Table: Customers                                              */
/* Description: Stores customer-specific information.            */
/*==============================================================*/
CREATE TABLE Customers
(
    -- Same ID as the related Person.
    Id INT PRIMARY KEY, 

    -- Internal notes about the customer.
    Notes NVARCHAR(300) NULL,

    CONSTRAINT FK_Customers_People
        FOREIGN KEY (Id)
        REFERENCES People(Id)
);Users
GO 

/*==============================================================*/
/* Table: Suppliers                                              */
/* Description: Stores supplier-specific information.           */
/*==============================================================*/
CREATE TABLE Suppliers
(
    -- Same ID as the related Person.
    Id INT PRIMARY KEY, 

    CONSTRAINT FK_Suppliers_People
        FOREIGN KEY (Id)
        REFERENCES People(Id)
);
GO
 

/*==============================================================================
    TABLE: UserPreferences

    Description:
    Stores personal UI settings.

==============================================================================*/

CREATE TABLE UserPreferences
(
    UserId INT,

    Language TINYINT NOT NULL,

    Theme TINYINT NOT NULL, 

    CONSTRAINT PK_UserPreferences
        PRIMARY KEY(UserId),

    CONSTRAINT FK_UserPreferences_Users
        FOREIGN KEY(UserId)
        REFERENCES Users(Id),

    CONSTRAINT CK_UserPreferences_Language
        CHECK(Language IN (1,2)),

    CONSTRAINT CK_UserPreferences_Theme
        CHECK(Theme IN (1,2,3))
);
GO

/*==============================================================================
    TABLE: BusinessSettings

    Description:
    Global application settings.

    Notes:
        - Only one row is allowed.
        - SettingsId must always equal 1.
==============================================================================*/
CREATE TABLE BusinessSettings
(
    SettingsId TINYINT,

    CompanyName NVARCHAR(150) NOT NULL,

    Phone VARCHAR(20) NULL,

    Address NVARCHAR(300) NULL,

    Currency TINYINT NOT NULL,

    EnableDiscounts BIT NOT NULL,

    CustomerReceiptPrintMode TINYINT NOT NULL,

    InternalReceiptPrintMode TINYINT NOT NULL,

    MaxSuspendedInvoices TINYINT NOT NULL,

    FailedLoginAlertThreshold TINYINT NOT NULL,

    MaximumReturnRate DECIMAL(5,2) NOT NULL,

    PasswordExpirationDays SMALLINT NULL,

    BusinessDayStartTime TIME(0) NOT NULL,

    CONSTRAINT PK_BusinessSettings
        PRIMARY KEY(SettingsId),

    CONSTRAINT CK_BusinessSettings_OnlyOneRow
        CHECK(SettingsId = 1),

    CONSTRAINT CK_BusinessSettings_Currency
        CHECK(Currency IN (1,2,3,4,5)),

    CONSTRAINT CK_BusinessSettings_CustomerReceiptPrintMode
        CHECK(CustomerReceiptPrintMode IN (1,2,3)),

    CONSTRAINT CK_BusinessSettings_InternalReceiptPrintMode
        CHECK(InternalReceiptPrintMode IN (1,2,3)),

    CONSTRAINT CK_BusinessSettings_MaxSuspended
        CHECK(MaxSuspendedInvoices IN (1,2,3)),

    CONSTRAINT CK_BusinessSettings_FailedLoginAlertThreshold
        CHECK(FailedLoginAlertThreshold >= 1),

    CONSTRAINT CK_BusinessSettings_MaximumReturnRate
        CHECK(MaximumReturnRate BETWEEN 0 AND 100),

    CONSTRAINT CK_BusinessSettings_PasswordExpiration
        CHECK(PasswordExpirationDays IS NULL OR PasswordExpirationDays >= 1)
);
GO

/*==============================================================================
    Seed Data
==============================================================================*/
INSERT INTO BusinessSettings
(
    SettingsId,
    CompanyName,
    Phone,
    Address,
    Currency,
    EnableDiscounts,
    CustomerReceiptPrintMode,
    InternalReceiptPrintMode,
    MaxSuspendedInvoices,
    FailedLoginAlertThreshold,
    MaximumReturnRate,
    PasswordExpirationDays,
    BusinessDayStartTime
)
VALUES
(
    1,
    '',
    '',
    '',
    1,          -- Currency
    1,          -- Enable Discounts

    3,          -- CustomerReceiptPrintMode (Automatic)
    1,          -- InternalReceiptPrintMode (Disabled)

    2,          -- Max Suspended Invoices

    5,          -- Failed Login Alert Threshold

    10.00,      -- Maximum Return Rate (%)

    90,         -- Password Expiration Days

    '00:00'     -- Business Day Starts
);
GO



/*==============================================================================
    TABLE: Categories

    Description:
    Product categories displayed in POS.

==============================================================================*/

CREATE TABLE Categories
(
    CategoryId INT IDENTITY(1,1),

    Name NVARCHAR(100) NOT NULL,

    DisplayOrder SMALLINT NOT NULL,

    Status TINYINT NOT NULL,

    CONSTRAINT PK_Categories
        PRIMARY KEY(CategoryId),

    CONSTRAINT CK_Categories_Status
        CHECK(Status IN (1,2,3))
);
GO

/*------------------------------------------------------------------------------
    Unique Category Name
------------------------------------------------------------------------------*/

CREATE UNIQUE INDEX UQ_Categories_Name
ON Categories(Name)
WHERE Status <> 3;
GO

/*------------------------------------------------------------------------------
    Display Order Index
------------------------------------------------------------------------------*/

CREATE INDEX IX_Categories_DisplayOrder
ON Categories(DisplayOrder);
GO

/*==============================================================================
    TABLE: Products

    Description:
    Main product.

    Examples:
        Pepsi
        Chips
        Chocolate

==============================================================================*/

CREATE TABLE Products
(
    ProductId INT IDENTITY(1,1),

    CategoryId INT NOT NULL,

    Name NVARCHAR(150) NOT NULL,

    DisplayOrder SMALLINT NOT NULL,

    Status TINYINT NOT NULL,

    CONSTRAINT PK_Products
        PRIMARY KEY(ProductId),

    CONSTRAINT FK_Products_Categories
        FOREIGN KEY(CategoryId)
        REFERENCES Categories(CategoryId),

    CONSTRAINT CK_Products_Status
        CHECK(Status IN (1,2,3))
);
GO

/*------------------------------------------------------------------------------
    Product Name
------------------------------------------------------------------------------*/

CREATE UNIQUE INDEX UQ_Products_Category_Name
ON Products(CategoryId, Name)
WHERE Status <> 3;
GO

/*------------------------------------------------------------------------------
    Display Order
------------------------------------------------------------------------------*/

CREATE INDEX IX_Products_DisplayOrder
ON Products(DisplayOrder);
GO

/*==============================================================================
    TABLE: ProductVariants

    Description:
    Sellable product variant.

    Examples:
        Pepsi 330 ml
        Pepsi 2 L
        Chips Large
        Chips Small

==============================================================================*/

CREATE TABLE ProductVariants
(
    VariantId INT IDENTITY(1,1),

    ProductId INT NOT NULL,

    Name NVARCHAR(100) NOT NULL,

    Barcode VARCHAR(100) NULL,

    SellingPrice DECIMAL(18,2) NOT NULL,

    CostPrice DECIMAL(18,2) NOT NULL,

    IsTracked BIT NOT NULL,

    Quantity DECIMAL(18,2) NOT NULL,

    MinimumQuantity DECIMAL(18,2) NOT NULL,

    Status TINYINT NOT NULL,

    CONSTRAINT PK_ProductVariants
        PRIMARY KEY(VariantId),

    CONSTRAINT FK_ProductVariants_Products
        FOREIGN KEY(ProductId)
        REFERENCES Products(ProductId),

    CONSTRAINT CK_ProductVariants_Status
        CHECK(Status IN (1,2,3)),

    CONSTRAINT CK_ProductVariants_Quantity
        CHECK(Quantity >= 0),

    CONSTRAINT CK_ProductVariants_MinimumQuantity
        CHECK(MinimumQuantity >= 0),

    CONSTRAINT CK_ProductVariants_Prices
        CHECK
        (
            SellingPrice >= 0
            AND
            CostPrice >= 0
        )
);
GO

/*------------------------------------------------------------------------------
    Variant Name
------------------------------------------------------------------------------*/

CREATE UNIQUE INDEX UQ_ProductVariants_Product_Name
ON ProductVariants(ProductId, Name)
WHERE Status <> 3;
GO

/*------------------------------------------------------------------------------
    Barcode
------------------------------------------------------------------------------*/

CREATE UNIQUE INDEX UQ_ProductVariants_Barcode
ON ProductVariants(Barcode)
WHERE Barcode IS NOT NULL;
GO

/*------------------------------------------------------------------------------
    Product Index
------------------------------------------------------------------------------*/

CREATE INDEX IX_ProductVariants_ProductId
ON ProductVariants(ProductId);
GO

/*==============================================================================
    TABLE: QuickAccessGroups

    Description:
    Favorite groups for every user.

==============================================================================*/

CREATE TABLE QuickAccessGroups
(
    GroupId INT IDENTITY(1,1),

    UserId INT NOT NULL,

    Name NVARCHAR(100) NOT NULL,

    DisplayOrder SMALLINT NOT NULL,

    CONSTRAINT PK_QuickAccessGroups
        PRIMARY KEY(GroupId),

    CONSTRAINT FK_QuickAccessGroups_Users
        FOREIGN KEY(UserId)
        REFERENCES Users(Id)
);
GO

/*------------------------------------------------------------------------------
    Group Name
------------------------------------------------------------------------------*/

CREATE UNIQUE INDEX UQ_QuickAccessGroups_User_Name
ON QuickAccessGroups(UserId, Name);
GO

/*==============================================================================
    TABLE: QuickAccessItems

    Description:
    Variants inside favorite groups.

==============================================================================*/

CREATE TABLE QuickAccessItems
(
    ItemId INT IDENTITY(1,1),

    GroupId INT NOT NULL,

    VariantId INT NOT NULL,

    DisplayOrder SMALLINT NOT NULL,

    CONSTRAINT PK_QuickAccessItems
        PRIMARY KEY(ItemId),

    CONSTRAINT FK_QuickAccessItems_Groups
        FOREIGN KEY(GroupId)
        REFERENCES QuickAccessGroups(GroupId),

    CONSTRAINT FK_QuickAccessItems_Variants
        FOREIGN KEY(VariantId)
        REFERENCES ProductVariants(VariantId)
);
GO

/*------------------------------------------------------------------------------
    Prevent Duplicate Variant
------------------------------------------------------------------------------*/

CREATE UNIQUE INDEX UQ_QuickAccessItems_Group_Variant
ON QuickAccessItems(GroupId, VariantId);
GO


/*==============================================================================
    TABLE: CashSessions

    Description:
    Cashier working shift.

==============================================================================*/

CREATE TABLE CashSessions
(
    SessionId INT IDENTITY(1,1),

    UserId INT NOT NULL,

    BusinessDate DATE NOT NULL,

    OpeningCash DECIMAL(18,2) NOT NULL,

    CashierClosingCash DECIMAL(18,2) NULL,

    ManagerClosingCash DECIMAL(18,2) NULL,

    Status TINYINT NOT NULL,

    OpenedAt DATETIME2 NOT NULL,

    ClosedAt DATETIME2 NULL,

    ReviewedAt DATETIME2 NULL,

    ReviewedByUserId INT NULL,

    CONSTRAINT PK_CashSessions
        PRIMARY KEY(SessionId),

    CONSTRAINT FK_CashSessions_User
        FOREIGN KEY(UserId)
        REFERENCES Users(Id),

    CONSTRAINT FK_CashSessions_ReviewedByUser
        FOREIGN KEY(ReviewedByUserId)
        REFERENCES Users(Id),

    CONSTRAINT CK_CashSessions_Status
        CHECK(Status IN (1,2,3))

        CONSTRAINT CK_CashSessions_OpeningCash
    CHECK (OpeningCash >= 0),

CONSTRAINT CK_CashSessions_CashierClosingCash
    CHECK (CashierClosingCash IS NULL OR CashierClosingCash >= 0),

CONSTRAINT CK_CashSessions_ManagerClosingCash
    CHECK (ManagerClosingCash IS NULL OR ManagerClosingCash >= 0),
);
GO

/*------------------------------------------------------------------------------
    Fast lookup for active shift.
------------------------------------------------------------------------------*/

CREATE INDEX IX_CashSessions_User_Status
ON CashSessions(UserId, Status);
GO



/*==============================================================================
    TABLE: Invoices

    Description:
    Sales invoices.

==============================================================================*/

CREATE TABLE Invoices
(
    InvoiceId BIGINT IDENTITY(1,1),

    SessionId INT NOT NULL,

    CustomerId INT NULL,

    InvoiceNumber INT NOT NULL,

    BusinessDate DATE NOT NULL,

    UserId INT NULL,

    CustomerNameSnapshot NVARCHAR(100) NULL,

    CustomerPhoneSnapshot VARCHAR(20) NULL,

    CustomerAddressSnapshot NVARCHAR(300) NULL,

    PaymentMethod TINYINT NOT NULL,

    SubTotal DECIMAL(18,2) NOT NULL,

    DiscountAmount DECIMAL(18,2) NULL,

    DeliveryFee DECIMAL(18,2) NULL,

    Total DECIMAL(18,2) NOT NULL,

    Status TINYINT NOT NULL,

    CONSTRAINT PK_Invoices
        PRIMARY KEY(InvoiceId),

    CONSTRAINT FK_Invoices_CashSessions
        FOREIGN KEY(SessionId)
        REFERENCES CashSessions(SessionId),

    CONSTRAINT FK_Invoices_Users
        FOREIGN KEY(UserId)
        REFERENCES Users(Id),

    CONSTRAINT FK_Invoices_Customers
        FOREIGN KEY(CustomerId)
        REFERENCES Customers(Id),

    CONSTRAINT CK_Invoices_Status
        CHECK(Status IN (1,2,3,4)),

    CONSTRAINT CK_Invoices_PaymentMethod
        CHECK(PaymentMethod IN (1,2,3,4))
);
GO


/*------------------------------------------------------------------------------
    Invoice Number

    Example:

    2026-07-01
        1
        2
        3

    2026-07-02
        1
        2

------------------------------------------------------------------------------*/

CREATE UNIQUE INDEX UQ_Invoices_BusinessDate_InvoiceNumber
ON Invoices(BusinessDate, InvoiceNumber);
GO


CREATE INDEX IX_Invoices_SessionId
ON Invoices(SessionId);
GO



/*==============================================================================
    TABLE: InvoiceItems

    Description:
    Invoice lines.

==============================================================================*/

CREATE TABLE InvoiceItems
(
    ItemId BIGINT IDENTITY(1,1),

    InvoiceId BIGINT NOT NULL,

    VariantId INT NOT NULL,

    ProductNameSnapshot NVARCHAR(150) NOT NULL,

    VariantNameSnapshot NVARCHAR(100) NOT NULL,

    UnitPriceSnapshot DECIMAL(18,2) NOT NULL,

    UnitCostSnapshot DECIMAL(18,2) NOT NULL,

    Quantity DECIMAL(18,2) NOT NULL,

    LineTotal DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_InvoiceItems
        PRIMARY KEY(ItemId),

    CONSTRAINT FK_InvoiceItems_Invoices
        FOREIGN KEY(InvoiceId)
        REFERENCES Invoices(InvoiceId),

    CONSTRAINT FK_InvoiceItems_ProductVariants
        FOREIGN KEY(VariantId)
        REFERENCES ProductVariants(VariantId),

    CONSTRAINT CK_InvoiceItems_Quantity
        CHECK(Quantity > 0),

    CONSTRAINT CK_InvoiceItems_UnitPrice
        CHECK(UnitPriceSnapshot >= 0),

    CONSTRAINT CK_InvoiceItems_LineTotal
        CHECK(LineTotal >= 0)
);
GO




CREATE INDEX IX_InvoiceItems_InvoiceId
ON InvoiceItems(InvoiceId);
GO




/*==============================================================================
    TABLE: SuspendedInvoices

    Description:
    Saved draft invoices that can be resumed later.

==============================================================================*/

CREATE TABLE SuspendedInvoices
(
    SuspendedInvoiceId BIGINT IDENTITY(1,1),

    SessionId INT NOT NULL,

    CustomerId INT NULL,

    BusinessDate DATE NOT NULL,

    UserId INT NOT NULL,

    CustomerNameSnapshot NVARCHAR(100) NULL,

    CustomerPhoneSnapshot VARCHAR(20) NULL,

    CustomerAddressSnapshot NVARCHAR(300) NULL,

    SubTotal DECIMAL(18,2) NOT NULL,

    DiscountAmount DECIMAL(18,2) NULL,

    DeliveryFee DECIMAL(18,2) NULL,

    Total DECIMAL(18,2) NOT NULL,

    SuspendedAt DATETIME2 NOT NULL,

    LastModifiedAt DATETIME2 NOT NULL,

    CONSTRAINT PK_SuspendedInvoices
        PRIMARY KEY (SuspendedInvoiceId),

    CONSTRAINT FK_SuspendedInvoices_CashSessions
        FOREIGN KEY (SessionId)
        REFERENCES CashSessions(SessionId),

    CONSTRAINT FK_SuspendedInvoices_Users
        FOREIGN KEY (UserId)
        REFERENCES Users(Id),

    CONSTRAINT FK_SuspendedInvoices_Customers
        FOREIGN KEY (CustomerId)
        REFERENCES Customers(Id)
);
GO

/*------------------------------------------------------------------------------
    Fast lookup by Session
------------------------------------------------------------------------------*/

CREATE INDEX IX_SuspendedInvoices_SessionId
ON SuspendedInvoices(SessionId);
GO

/*------------------------------------------------------------------------------
    Fast lookup by User
------------------------------------------------------------------------------*/

CREATE INDEX IX_SuspendedInvoices_UserId
ON SuspendedInvoices(UserId);
GO

/*------------------------------------------------------------------------------
    Recently Suspended
------------------------------------------------------------------------------*/

CREATE INDEX IX_SuspendedInvoices_SuspendedAt
ON SuspendedInvoices(SuspendedAt DESC);
GO



/*==============================================================================
    TABLE: SuspendedInvoiceItems

    Description:
    Items belonging to suspended invoices.

==============================================================================*/

CREATE TABLE SuspendedInvoiceItems
(
    ItemId BIGINT IDENTITY(1,1),

    SuspendedInvoiceId BIGINT NOT NULL,

    VariantId INT NOT NULL,

    ProductNameSnapshot NVARCHAR(150) NOT NULL,

    VariantNameSnapshot NVARCHAR(100) NOT NULL,

    UnitPriceSnapshot DECIMAL(18,2) NOT NULL,

    Quantity DECIMAL(18,2) NOT NULL,

    LineTotal DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_SuspendedInvoiceItems
        PRIMARY KEY(ItemId),

    CONSTRAINT FK_SuspendedInvoiceItems_Invoices
        FOREIGN KEY(SuspendedInvoiceId)
        REFERENCES SuspendedInvoices(SuspendedInvoiceId),

    CONSTRAINT FK_SuspendedInvoiceItems_ProductVariants
        FOREIGN KEY(VariantId)
        REFERENCES ProductVariants(VariantId),

    CONSTRAINT CK_SuspendedInvoiceItems_Quantity
        CHECK (Quantity > 0),

    CONSTRAINT CK_SuspendedInvoiceItems_UnitPrice
        CHECK (UnitPriceSnapshot >= 0),

    CONSTRAINT CK_SuspendedInvoiceItems_LineTotal
        CHECK (LineTotal >= 0)
);
GO

/*------------------------------------------------------------------------------
    Invoice Items
------------------------------------------------------------------------------*/

CREATE INDEX IX_SuspendedInvoiceItems_InvoiceId
ON SuspendedInvoiceItems(SuspendedInvoiceId);
GO

/*------------------------------------------------------------------------------
    Variant
------------------------------------------------------------------------------*/

CREATE INDEX IX_SuspendedInvoiceItems_VariantId
ON SuspendedInvoiceItems(VariantId);
GO


 
CREATE TABLE ReturnedInvoices
(
    ReturnedInvoiceId BIGINT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Returns PRIMARY KEY,

    InvoiceId BIGINT NOT NULL,

    UserId Int NOT NULL,

    ReturnDate DATETIME2 NOT NULL
        CONSTRAINT DF_Returns_ReturnDate DEFAULT SYSUTCDATETIME(),

    Reason NVARCHAR(500) NULL,

    TotalAmount DECIMAL(18,2) NOT NULL,

    Status TINYINT NOT NULL
        CONSTRAINT DF_Returns_Status DEFAULT 1,

    CONSTRAINT FK_Returns_Invoices
        FOREIGN KEY (InvoiceId)
        REFERENCES Invoices(InvoiceId),

    CONSTRAINT FK_Returns_Users
        FOREIGN KEY (UserId)
        REFERENCES Users(Id),

    CONSTRAINT CK_Returns_TotalAmount
        CHECK (TotalAmount >= 0)
);



CREATE TABLE ReturnedInvoiceItems
(
    ItemId BIGINT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_ReturnItems PRIMARY KEY,

    ReturnedInvoiceId BIGINT NOT NULL,

    InvoiceItemId BIGINT NOT NULL,

    Quantity DECIMAL(18,2) NOT NULL,

    UnitPriceSnapshot DECIMAL(18,2) NOT NULL,

    LineTotal DECIMAL(18,2) NOT NULL,

    CONSTRAINT FK_ReturnItems_Returns
        FOREIGN KEY (ReturnedInvoiceId)
        REFERENCES ReturnedInvoices(ReturnedInvoiceId),

    CONSTRAINT FK_ReturnItems_InvoiceItems
        FOREIGN KEY (InvoiceItemId)
        REFERENCES InvoiceItems(ItemId),

    CONSTRAINT CK_ReturnItems_Quantity
        CHECK (Quantity > 0),

    CONSTRAINT CK_ReturnItems_UnitPrice
        CHECK (UnitPriceSnapshot >= 0),

    CONSTRAINT CK_ReturnItems_LineTotal
        CHECK (LineTotal >= 0)
);


 /*==============================================================================
    TABLE: InventorySessions

    Description:
    Inventory count performed after closing a cash session.

==============================================================================*/

CREATE TABLE InventorySessions
(
    InventorySessionId INT IDENTITY(1,1),

    SessionId INT NOT NULL,

    ReviewedBy INT NULL,

    Status TINYINT NOT NULL,

    Notes NVARCHAR(300) NULL,

    StartedAt DATETIME2 NOT NULL,

    FinishedAt DATETIME2 NULL,

    ReviewedAt DATETIME2 NULL,

    CONSTRAINT PK_InventorySessions
        PRIMARY KEY(InventorySessionId),

    CONSTRAINT FK_InventorySessions_CashSessions
        FOREIGN KEY(SessionId)
        REFERENCES CashSessions(SessionId),

    CONSTRAINT FK_InventorySessions_ReviewedBy
        FOREIGN KEY(ReviewedBy)
        REFERENCES Users(Id),

    CONSTRAINT CK_InventorySessions_Status
        CHECK(Status IN (1,2,3))
);
GO

CREATE UNIQUE INDEX UQ_InventorySessions_Session
ON InventorySessions(SessionId);
GO

/*==============================================================================
    TABLE: InventorySessionItems

    Description:
    Inventory details for tracked variants.

==============================================================================*/

CREATE TABLE InventorySessionItems
(
    ItemId INT IDENTITY(1,1),

    InventorySessionId INT NOT NULL,

    VariantId INT NOT NULL,

    SystemQuantity DECIMAL(18,2) NOT NULL,

    ActualQuantity DECIMAL(18,2) NOT NULL,

    Notes NVARCHAR(200) NULL,

    CONSTRAINT PK_InventorySessionItems
        PRIMARY KEY(ItemId),

    CONSTRAINT FK_InventorySessionItems_Session
        FOREIGN KEY(InventorySessionId)
        REFERENCES InventorySessions(InventorySessionId),

    CONSTRAINT FK_InventorySessionItems_Variant
        FOREIGN KEY(VariantId)
        REFERENCES ProductVariants(VariantId),

    CONSTRAINT CK_Inventory_SystemQty
        CHECK(SystemQuantity >= 0),

    CONSTRAINT CK_Inventory_ActualQty
        CHECK(ActualQuantity >= 0)
);
GO

CREATE INDEX IX_InventoryItems_Session
ON InventorySessionItems(InventorySessionId);
GO

/*==============================================================================
    TABLE: AuditLogs

    Description:
    System audit log.

==============================================================================*/
 


CREATE TABLE AuditLogs
(
    AuditId BIGINT IDENTITY(1,1),

    ReviewedByUserId INT NULL,

    CreatedByUserId INT NOT NULL,

    Action TINYINT NOT NULL,

    Severity TINYINT NOT NULL,

    EntityName NVARCHAR(100) NULL,

    EntityId BIGINT NULL,

    Details NVARCHAR(MAX) NULL,

    CreatedAt DATETIME2 NOT NULL,
    
    ReviewedAt DATETIME2 NULL,

    CONSTRAINT PK_AuditLogs
    PRIMARY KEY(AuditId), 
     
    CONSTRAINT FK_AuditLogs_ReviewedByUser
    FOREIGN KEY(ReviewedByUserId)
    REFERENCES Users(Id),
    
    CONSTRAINT FK_AuditLogs_CreatedByUser
    FOREIGN KEY(CreatedByUserId)
    REFERENCES Users(Id),

    CONSTRAINT CK_Audit_Severity
        CHECK(Severity IN (1,2,3))
);
GO

CREATE INDEX IX_AuditLogs_Date
ON AuditLogs(CreatedAt DESC);
GO

CREATE INDEX IX_AuditLogs_ReviewedByUser
ON AuditLogs(ReviewedByUserId);
GO

CREATE INDEX IX_AuditLogs_CreatedByUser
ON AuditLogs(CreatedByUserId);
GO

CREATE INDEX IX_AuditLogs_Entity
ON AuditLogs(EntityName, EntityId);
GO