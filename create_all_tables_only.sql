-- COMPLETE TABLES ONLY SCRIPT
-- This script creates ALL tables for AnasSertAccountingDB without stored procedures
-- Generated from complete_full_database_recreation.sql

USE master;
GO

-- Drop database if exists
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'AnasSertAccountingDB')
BEGIN
    ALTER DATABASE AnasSertAccountingDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE AnasSertAccountingDB;
END
GO

-- Create database
CREATE DATABASE AnasSertAccountingDB;
GO

USE AnasSertAccountingDB;
GO

-- Enable necessary settings
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- ============================================
-- CREATE ALL TABLES
-- ============================================

-- Companies table
CREATE TABLE Companies (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CompanyName NVARCHAR(200) NOT NULL,
    CompanyNameAR NVARCHAR(200) NOT NULL,
    CompanyNameEN NVARCHAR(200) NULL,
    TaxNumber NVARCHAR(50) NOT NULL,
    CommercialRegister NVARCHAR(100) NULL,
    Address NVARCHAR(500) NOT NULL,
    City NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NULL,
    Type INT NOT NULL DEFAULT 1, -- CompanyType enum (Subsidiary = 1)
    CurrencyCode NVARCHAR(3) DEFAULT 'LYD',
    FiscalYearStart DATE DEFAULT '2024-01-01',
    IsActive BIT DEFAULT 1,
    ParentCompanyId INT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Companies_Parent FOREIGN KEY (ParentCompanyId) REFERENCES Companies(Id),
    CONSTRAINT UQ_TaxNumber UNIQUE (TaxNumber)
);
GO

-- Users table
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(256) NOT NULL UNIQUE,
    Email NVARCHAR(256) NOT NULL,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(20) NULL,
    IsActive BIT DEFAULT 1 NOT NULL,
    EmailConfirmed BIT DEFAULT 0 NOT NULL,
    LastLoginDate DATETIME2 NULL,
    FailedLoginAttempts INT DEFAULT 0 NULL,
    LockoutEnd DATETIME2 NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL
);
GO

-- Roles table
CREATE TABLE Roles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(256) NOT NULL UNIQUE,
    Description NVARCHAR(500) NULL,
    IsSystemRole BIT DEFAULT 0 NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL
);
GO

-- Permissions table
CREATE TABLE Permissions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PermissionName NVARCHAR(256) NOT NULL,
    Description NVARCHAR(500) NULL,
    Module NVARCHAR(100) NOT NULL,
    PermissionType NVARCHAR(50) NOT NULL,
    Resource NVARCHAR(500) NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL
);
GO

-- UserRoles junction table
CREATE TABLE UserRoles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    RoleId INT NOT NULL,
    IsActive BIT DEFAULT 1 NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CONSTRAINT FK_UserRoles_User FOREIGN KEY (UserId) REFERENCES Users(Id),
    CONSTRAINT FK_UserRoles_Role FOREIGN KEY (RoleId) REFERENCES Roles(Id),
    CONSTRAINT UQ_UserRole UNIQUE (UserId, RoleId)
);
GO

-- RolePermissions junction table
CREATE TABLE RolePermissions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RoleId INT NOT NULL,
    PermissionId INT NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CONSTRAINT FK_RolePermissions_Role FOREIGN KEY (RoleId) REFERENCES Roles(Id),
    CONSTRAINT FK_RolePermissions_Permission FOREIGN KEY (PermissionId) REFERENCES Permissions(Id),
    CONSTRAINT UQ_RolePermission UNIQUE (RoleId, PermissionId)
);
GO

-- UserCompanies junction table
CREATE TABLE UserCompanies (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    CompanyId INT NOT NULL,
    IsActive BIT DEFAULT 1 NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CONSTRAINT FK_UserCompanies_User FOREIGN KEY (UserId) REFERENCES Users(Id),
    CONSTRAINT FK_UserCompanies_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id),
    CONSTRAINT UQ_UserCompany UNIQUE (UserId, CompanyId)
);
GO

-- ChartOfAccounts table
CREATE TABLE ChartOfAccounts (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AccountCode NVARCHAR(50) NOT NULL,
    AccountNameAR NVARCHAR(200) NOT NULL,
    AccountNameEN NVARCHAR(200) NULL,
    Type INT NOT NULL, -- AccountType enum
    AccountNature INT NOT NULL, -- AccountNature enum
    CompanyId INT NOT NULL,
    ParentAccountId INT NULL,
    Level INT DEFAULT 1,
    IsActive BIT DEFAULT 1,
    Taxable BIT DEFAULT 0,
    CurrentBalance DECIMAL(18,2) DEFAULT 0,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_ChartOfAccounts_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id),
    CONSTRAINT FK_ChartOfAccounts_Parent FOREIGN KEY (ParentAccountId) REFERENCES ChartOfAccounts(Id),
    CONSTRAINT UQ_AccountCode_Company UNIQUE (AccountCode, CompanyId)
);
GO

-- Customers table
CREATE TABLE Customers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerCode NVARCHAR(50) NOT NULL UNIQUE,
    CustomerName NVARCHAR(200) NOT NULL,
    CustomerNameAR NVARCHAR(200) NULL,
    CustomerType INT NOT NULL, -- CustomerType enum
    TaxNumber NVARCHAR(50) NULL,
    TaxCardNumber NVARCHAR(50) NULL,
    CommercialRegister NVARCHAR(100) NULL,
    Address NVARCHAR(500) NULL,
    City NVARCHAR(100) NULL,
    Phone NVARCHAR(20) NULL,
    Email NVARCHAR(100) NULL,
    CompanyId INT NOT NULL,
    CreditLimit DECIMAL(18,2) DEFAULT 0,
    CurrentBalance DECIMAL(18,2) DEFAULT 0,
    PaymentTerms INT DEFAULT 30,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Customers_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
GO

-- Suppliers table
CREATE TABLE Suppliers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    SupplierCode NVARCHAR(50) NOT NULL UNIQUE,
    SupplierName NVARCHAR(200) NOT NULL,
    SupplierNameAR NVARCHAR(200) NULL,
    SupplierType INT NOT NULL, -- SupplierType enum
    TaxNumber NVARCHAR(50) NULL,
    TaxCardNumber NVARCHAR(50) NULL,
    CommercialRegister NVARCHAR(100) NULL,
    Address NVARCHAR(500) NULL,
    City NVARCHAR(100) NULL,
    Phone NVARCHAR(20) NULL,
    Email NVARCHAR(100) NULL,
    CompanyId INT NOT NULL,
    PaymentTerms INT DEFAULT 30,
    CurrentBalance DECIMAL(18,2) DEFAULT 0,
    BankDetails NVARCHAR(500) NULL,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Suppliers_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
GO

-- Projects table
CREATE TABLE Projects (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ProjectCode NVARCHAR(50) NOT NULL UNIQUE,
    ProjectName NVARCHAR(200) NOT NULL,
    ProjectDescription NVARCHAR(1000) NULL,
    CustomerId INT NOT NULL,
    CompanyId INT NOT NULL,
    ContractNumber NVARCHAR(100) NOT NULL,
    ContractValue DECIMAL(18,2) NOT NULL,
    ContractDate DATE NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    ActualEndDate DATE NULL,
    ProjectStatus INT NOT NULL, -- ProjectStatus enum
    ProjectManager NVARCHAR(100) NULL,
    ProjectLocation NVARCHAR(500) NULL,
    TotalBudget DECIMAL(18,2) DEFAULT 0,
    ActualCost DECIMAL(18,2) DEFAULT 0,
    RetentionPercentage DECIMAL(5,2) DEFAULT 5,
    WarrantyPeriod INT DEFAULT 12,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Projects_Customer FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    CONSTRAINT FK_Projects_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
GO

-- CostCenters table
CREATE TABLE CostCenters (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CostCenterCode NVARCHAR(50) NOT NULL UNIQUE,
    CostCenterName NVARCHAR(200) NOT NULL,
    CostCenterType INT NOT NULL, -- CostCenterType enum
    ParentCostCenterId INT NULL,
    CompanyId INT NOT NULL,
    ManagerId INT NULL,
    Budget DECIMAL(18,2) DEFAULT 0,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_CostCenters_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id),
    CONSTRAINT FK_CostCenters_Parent FOREIGN KEY (ParentCostCenterId) REFERENCES CostCenters(Id)
);
GO

-- Currencies table
CREATE TABLE Currencies (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CurrencyCode NVARCHAR(3) NOT NULL UNIQUE,
    CurrencyName NVARCHAR(100) NOT NULL,
    CurrencyNameAR NVARCHAR(100) NULL,
    Symbol NVARCHAR(10) NULL,
    ExchangeRate DECIMAL(18,6) DEFAULT 1,
    IsBaseCurrency BIT DEFAULT 0,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL
);
GO

-- GeneralJournals table
CREATE TABLE GeneralJournals (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    JournalNumber NVARCHAR(50) NOT NULL,
    JournalDate DATE NOT NULL,
    Description NVARCHAR(500) NOT NULL,
    Reference NVARCHAR(100) NULL,
    Source NVARCHAR(100) NULL,
    CompanyId INT NOT NULL,
    TotalDebit DECIMAL(18,2) DEFAULT 0,
    TotalCredit DECIMAL(18,2) DEFAULT 0,
    Status INT NOT NULL, -- JournalStatus enum
    PostedBy INT NULL,
    PostedDate DATETIME2 NULL,
    ApprovedBy INT NULL,
    ApprovedDate DATETIME2 NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_GeneralJournals_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
GO

-- EntryDetails table
CREATE TABLE EntryDetails (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    JournalId INT NOT NULL,
    AccountId INT NOT NULL,
    DebitAmount DECIMAL(18,2) DEFAULT 0,
    CreditAmount DECIMAL(18,2) DEFAULT 0,
    Description NVARCHAR(500) NULL,
    CostCenterId INT NULL,
    ProjectId INT NULL,
    CustomerId INT NULL,
    SupplierId INT NULL,
    TaxAmount DECIMAL(18,2) DEFAULT 0,
    ReferenceNumber NVARCHAR(100) NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_EntryDetails_Journal FOREIGN KEY (JournalId) REFERENCES GeneralJournals(Id),
    CONSTRAINT FK_EntryDetails_Account FOREIGN KEY (AccountId) REFERENCES ChartOfAccounts(Id),
    CONSTRAINT FK_EntryDetails_CostCenter FOREIGN KEY (CostCenterId) REFERENCES CostCenters(Id),
    CONSTRAINT FK_EntryDetails_Project FOREIGN KEY (ProjectId) REFERENCES Projects(Id),
    CONSTRAINT FK_EntryDetails_Customer FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    CONSTRAINT FK_EntryDetails_Supplier FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id)
);
GO

-- Employees table
CREATE TABLE Employees (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeCode NVARCHAR(50) NOT NULL UNIQUE,
    EmployeeNameAR NVARCHAR(200) NOT NULL,
    EmployeeNameEN NVARCHAR(200) NULL,
    NationalId NVARCHAR(50) NOT NULL,
    Position NVARCHAR(100) NULL,
    Department NVARCHAR(100) NULL,
    BasicSalary DECIMAL(18,2) DEFAULT 0,
    BankAccountNumber NVARCHAR(50) NULL,
    Status INT NOT NULL DEFAULT 0, -- EmployeeStatus enum (Active = 0)
    CompanyId INT NOT NULL,
    CostCenterId INT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Employees_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id),
    CONSTRAINT FK_Employees_CostCenter FOREIGN KEY (CostCenterId) REFERENCES CostCenters(Id)
);
GO

-- EmployeeAttendances table
CREATE TABLE EmployeeAttendances (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId INT NOT NULL,
    CheckInTime DATETIME2 NOT NULL,
    CheckOutTime DATETIME2 NULL,
    WorkingHours DECIMAL(5,2) DEFAULT 0,
    AttendanceType NVARCHAR(50) DEFAULT 'Regular',
    Notes NVARCHAR(500) NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_EmployeeAttendances_Employee FOREIGN KEY (EmployeeId) REFERENCES Employees(Id)
);
GO

-- Inventory table
CREATE TABLE Inventory (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ItemCode NVARCHAR(50) NOT NULL UNIQUE,
    ItemName NVARCHAR(200) NOT NULL,
    ItemNameAR NVARCHAR(200) NULL,
    Description NVARCHAR(500) NULL,
    Category NVARCHAR(100) NULL,
    Unit NVARCHAR(50) NOT NULL,
    CostPrice DECIMAL(18,2) DEFAULT 0,
    SellingPrice DECIMAL(18,2) DEFAULT 0,
    MinStockLevel DECIMAL(18,2) DEFAULT 0,
    MaxStockLevel DECIMAL(18,2) DEFAULT 0,
    CurrentStock DECIMAL(18,2) DEFAULT 0,
    ReservedStock DECIMAL(18,2) DEFAULT 0,
    CompanyId INT NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Inventory_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
GO

-- InventoryBatches table
CREATE TABLE InventoryBatches (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BatchNumber NVARCHAR(100) NOT NULL,
    ItemId INT NOT NULL,
    Quantity DECIMAL(18,2) NOT NULL,
    UnitCost DECIMAL(18,2) NOT NULL,
    ExpiryDate DATE NULL,
    ManufactureDate DATE NULL,
    SupplierId INT NULL,
    Location NVARCHAR(200) NULL,
    Status INT NOT NULL, -- BatchStatus enum
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_InventoryBatches_Item FOREIGN KEY (ItemId) REFERENCES Inventory(Id),
    CONSTRAINT FK_InventoryBatches_Supplier FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id)
);
GO

-- CustomerInvoices table
CREATE TABLE CustomerInvoices (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceNumber NVARCHAR(50) NOT NULL,
    InvoiceDate DATE NOT NULL,
    DueDate DATE NOT NULL,
    CustomerId INT NOT NULL,
    CompanyId INT NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    TaxAmount DECIMAL(18,2) DEFAULT 0,
    DiscountAmount DECIMAL(18,2) DEFAULT 0,
    NetAmount DECIMAL(18,2) NOT NULL,
    Status INT NOT NULL, -- InvoiceStatus enum
    Reference NVARCHAR(100) NULL,
    Notes NVARCHAR(500) NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_CustomerInvoices_Customer FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    CONSTRAINT FK_CustomerInvoices_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
GO

-- SupplierInvoices table
CREATE TABLE SupplierInvoices (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceNumber NVARCHAR(50) NOT NULL,
    InvoiceDate DATE NOT NULL,
    DueDate DATE NOT NULL,
    SupplierId INT NOT NULL,
    CompanyId INT NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    TaxAmount DECIMAL(18,2) DEFAULT 0,
    DiscountAmount DECIMAL(18,2) DEFAULT 0,
    NetAmount DECIMAL(18,2) NOT NULL,
    Status INT NOT NULL, -- InvoiceStatus enum
    Reference NVARCHAR(100) NULL,
    Notes NVARCHAR(500) NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_SupplierInvoices_Supplier FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id),
    CONSTRAINT FK_SupplierInvoices_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
GO

-- BankAccounts table
CREATE TABLE BankAccounts (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AccountNumber NVARCHAR(50) NOT NULL,
    AccountName NVARCHAR(200) NOT NULL,
    BankName NVARCHAR(200) NOT NULL,
    Branch NVARCHAR(100) NULL,
    IBAN NVARCHAR(34) NULL,
    SWIFT NVARCHAR(11) NULL,
    CurrencyCode NVARCHAR(3) DEFAULT 'LYD',
    CurrentBalance DECIMAL(18,2) DEFAULT 0,
    AvailableBalance DECIMAL(18,2) DEFAULT 0,
    Status INT NOT NULL, -- BankAccountStatus enum
    CompanyId INT NOT NULL,
    IsDefault BIT DEFAULT 0,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_BankAccounts_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
GO

-- Payments table
CREATE TABLE Payments (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PaymentNumber NVARCHAR(50) NOT NULL,
    PaymentDate DATE NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    PaymentMethod INT NOT NULL, -- PaymentMethod enum
    Reference NVARCHAR(100) NULL,
    Notes NVARCHAR(500) NULL,
    BankAccountId INT NULL,
    CompanyId INT NOT NULL,
    Status INT NOT NULL, -- PaymentStatus enum
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Payments_BankAccount FOREIGN KEY (BankAccountId) REFERENCES BankAccounts(Id),
    CONSTRAINT FK_Payments_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
GO

-- SecurityEvents table
CREATE TABLE SecurityEvents (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EventType INT NOT NULL,
    Severity INT NOT NULL DEFAULT 0,
    UserId INT NULL,
    UserName NVARCHAR(256) NULL,
    CompanyId INT NULL,
    IPAddress NVARCHAR(45) NOT NULL,
    UserAgent NVARCHAR(500) NULL,
    SessionId NVARCHAR(100) NULL,
    Description NVARCHAR(1000) NOT NULL,
    Details NVARCHAR(MAX) NULL,
    EventTime DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    Location NVARCHAR(200) NULL,
    RiskScore INT NOT NULL DEFAULT 0,
    IsBlocked BIT NOT NULL DEFAULT 0,
    BlockReason NVARCHAR(500) NULL,
    AlertSent BIT NOT NULL DEFAULT 0,
    AlertSentTime DATETIME2 NULL,
    ResponseAction NVARCHAR(500) NULL,
    CorrelationId NVARCHAR(100) NULL,
    RelatedEventId NVARCHAR(100) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_SecurityEvents_User FOREIGN KEY (UserId) REFERENCES Users(Id),
    CONSTRAINT FK_SecurityEvents_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
GO

-- BlockedIPs table
CREATE TABLE BlockedIPs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    IPAddress NVARCHAR(45) NOT NULL,
    Reason NVARCHAR(1000) NOT NULL,
    BlockedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UnblockDate DATETIME2 NULL,
    BlockedBy NVARCHAR(MAX) NULL,
    RelatedEventId NVARCHAR(100) NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL
);
GO

-- SecuritySettings table
CREATE TABLE SecuritySettings (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EnableTwoFactorAuth BIT NOT NULL DEFAULT 0,
    PasswordMinLength INT NOT NULL DEFAULT 8,
    RequireSpecialChars BIT NOT NULL DEFAULT 1,
    RequireNumbers BIT NOT NULL DEFAULT 1,
    RequireUppercase BIT NOT NULL DEFAULT 1,
    RequireLowercase BIT NOT NULL DEFAULT 1,
    PasswordExpiryDays INT NOT NULL DEFAULT 90,
    MaxLoginAttempts INT NOT NULL DEFAULT 5,
    LockoutDurationMinutes INT NOT NULL DEFAULT 30,
    EnableRateLimiting BIT NOT NULL DEFAULT 1,
    MaxRequestsPerMinute INT NOT NULL DEFAULT 100,
    MaxRequestsPerHour INT NOT NULL DEFAULT 1000,
    EnableSessionTimeout BIT NOT NULL DEFAULT 1,
    SessionTimeoutMinutes INT NOT NULL DEFAULT 30,
    EnableAuditLogging BIT NOT NULL DEFAULT 1,
    AuditRetentionDays INT NOT NULL DEFAULT 2555,
    EnableIPBlocking BIT NOT NULL DEFAULT 1,
    MaxFailedAttemptsBeforeBlock INT NOT NULL DEFAULT 10,
    IPBlockDurationHours INT NOT NULL DEFAULT 24,
    LastModified DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ModifiedBy NVARCHAR(MAX) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL
);
GO

-- SecurityAlertRules table
CREATE TABLE SecurityAlertRules (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RuleName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    EventType INT NOT NULL,
    MinSeverity INT NOT NULL DEFAULT 2,
    Conditions NVARCHAR(MAX) NULL,
    Threshold INT NOT NULL DEFAULT 1,
    TimeWindow BIGINT NOT NULL DEFAULT 36000000000,
    IsActive BIT NOT NULL DEFAULT 1,
    Recipients NVARCHAR(MAX) NULL,
    Actions NVARCHAR(MAX) NULL,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL
);
GO

-- AuditEntries table
CREATE TABLE AuditEntries (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TableName NVARCHAR(100) NOT NULL,
    RecordId NVARCHAR(50) NOT NULL,
    Action INT NOT NULL,
    UserId INT NULL,
    UserName NVARCHAR(256) NULL,
    CompanyId INT NULL,
    OldValues NVARCHAR(MAX) NULL,
    NewValues NVARCHAR(MAX) NULL,
    ChangedColumns NVARCHAR(MAX) NULL,
    Timestamp DATETIME2 NOT NULL,
    IPAddress NVARCHAR(45) NOT NULL,
    UserAgent NVARCHAR(500) NULL,
    SessionId NVARCHAR(100) NULL,
    TransactionId NVARCHAR(100) NULL,
    CorrelationId NVARCHAR(100) NULL,
    Module NVARCHAR(100) NULL,
    SubModule NVARCHAR(100) NULL,
    ActionDetails NVARCHAR(500) NULL,
    Severity INT NOT NULL DEFAULT 0,
    IsSensitive BIT NOT NULL DEFAULT 0,
    IsArchived BIT NOT NULL DEFAULT 0,
    RetentionDate DATETIME2 NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_AuditEntries_User FOREIGN KEY (UserId) REFERENCES Users(Id),
    CONSTRAINT FK_AuditEntries_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
GO

-- PaymentOrders table
CREATE TABLE PaymentOrders (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OrderNumber NVARCHAR(50) NOT NULL,
    OrderDate DATE NOT NULL,
    DueDate DATE NULL,
    VendorId INT NULL, -- Can be Supplier or Employee
    VendorType NVARCHAR(50) NOT NULL, -- Supplier, Employee
    Amount DECIMAL(18,2) NOT NULL,
    CurrencyCode NVARCHAR(3) DEFAULT 'LYD',
    PaymentMethod INT NOT NULL, -- PaymentMethod enum
    Status INT NOT NULL, -- PaymentStatus enum
    BankAccountId INT NULL,
    Reference NVARCHAR(100) NULL,
    Notes NVARCHAR(500) NULL,
    ApprovedBy INT NULL,
    ApprovedDate DATETIME2 NULL,
    ProcessedBy INT NULL,
    ProcessedDate DATETIME2 NULL,
    CompanyId INT NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_PaymentOrders_BankAccount FOREIGN KEY (BankAccountId) REFERENCES BankAccounts(Id),
    CONSTRAINT FK_PaymentOrders_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
GO

-- Payroll table (simplified)
CREATE TABLE Payroll (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId INT NOT NULL,
    PayrollPeriod NVARCHAR(50) NOT NULL, -- Month-Year
    PeriodStart DATE NOT NULL,
    PeriodEnd DATE NOT NULL,
    BasicSalary DECIMAL(18,2) NOT NULL,
    OvertimeHours DECIMAL(5,2) DEFAULT 0,
    OvertimeRate DECIMAL(18,2) DEFAULT 0,
    OvertimeAmount DECIMAL(18,2) DEFAULT 0,
    Allowances DECIMAL(18,2) DEFAULT 0,
    Deductions DECIMAL(18,2) DEFAULT 0,
    TaxAmount DECIMAL(18,2) DEFAULT 0,
    NetSalary DECIMAL(18,2) NOT NULL,
    Status INT NOT NULL, -- PayrollStatus enum
    ProcessedDate DATETIME2 NULL,
    ProcessedBy INT NULL,
    CompanyId INT NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Payroll_Employee FOREIGN KEY (EmployeeId) REFERENCES Employees(Id),
    CONSTRAINT FK_Payroll_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
GO

-- BankReconciliation tables
CREATE TABLE BankReconciliations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BankAccountId INT NOT NULL,
    StatementDate DATE NOT NULL,
    StatementBalance DECIMAL(18,2) NOT NULL,
    BookBalance DECIMAL(18,2) NOT NULL,
    Status INT NOT NULL DEFAULT 0, -- ReconciliationStatus enum
    ReconciledDate DATETIME2 NULL,
    ReconciledBy NVARCHAR(MAX) NULL,
    Notes NVARCHAR(500) NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_BankReconciliations_BankAccount FOREIGN KEY (BankAccountId) REFERENCES BankAccounts(Id)
);
GO

CREATE TABLE BankReconciliationItems (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BankReconciliationId INT NOT NULL,
    TransactionDate DATE NOT NULL,
    Description NVARCHAR(500) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    IsCleared BIT DEFAULT 0,
    ClearedDate DATETIME2 NULL,
    SystemTransactionId INT NULL,
    SystemTransactionType NVARCHAR(100) NULL,
    ReferenceNumber NVARCHAR(100) NULL,
    Notes NVARCHAR(500) NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_BankReconciliationItems_Reconciliation FOREIGN KEY (BankReconciliationId) REFERENCES BankReconciliations(Id)
);
GO

-- FixedAssets table
CREATE TABLE FixedAssets (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AssetCode NVARCHAR(50) NOT NULL UNIQUE,
    AssetName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(500) NULL,
    Category NVARCHAR(100) NULL,
    AcquisitionDate DATE NOT NULL,
    AcquisitionCost DECIMAL(18,2) NOT NULL,
    AccumulatedDepreciation DECIMAL(18,2) DEFAULT 0,
    CurrentValue DECIMAL(18,2) DEFAULT 0,
    DepreciationMethod INT NOT NULL,
    UsefulLifeYears INT NOT NULL,
    SalvageValue DECIMAL(18,2) DEFAULT 0,
    Location NVARCHAR(200) NULL,
    Status INT NOT NULL,
    CompanyId INT NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_FixedAssets_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
GO

-- Consolidations tables (basic structure)
CREATE TABLE ConsolidationRuns (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RunNumber NVARCHAR(50) NOT NULL,
    RunName NVARCHAR(200) NOT NULL,
    ConsolidationType INT NOT NULL DEFAULT 3, -- Monthly = 0, Quarterly = 1, Yearly = 2, Custom = 3
    PeriodStartDate DATE NOT NULL,
    PeriodEndDate DATE NOT NULL,
    HoldingCompanyId INT NOT NULL,
    Status INT NOT NULL DEFAULT 0, -- Draft = 0, InProgress = 1, Completed = 2, etc.
    RunDate DATETIME2 NULL,
    RunByUserId INT NULL,
    Notes NVARCHAR(1000) NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_ConsolidationRuns_HoldingCompany FOREIGN KEY (HoldingCompanyId) REFERENCES Companies(Id),
    CONSTRAINT FK_ConsolidationRuns_RunByUser FOREIGN KEY (RunByUserId) REFERENCES Users(Id)
);
GO

-- ConsolidationCompanies table
CREATE TABLE ConsolidationCompanies (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ConsolidationRunId INT NOT NULL,
    CompanyId INT NOT NULL,
    CurrencyCode NVARCHAR(3) NOT NULL DEFAULT 'LYD',
    ExchangeRate DECIMAL(18,6) DEFAULT 1,
    ExchangeRateDate DATETIME2 NOT NULL,
    IsIncluded BIT DEFAULT 1,
    ProcessedDate DATETIME2 NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_ConsolidationCompanies_Run FOREIGN KEY (ConsolidationRunId) REFERENCES ConsolidationRuns(Id),
    CONSTRAINT FK_ConsolidationCompanies_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
);
GO

-- ConsolidationEntries table
CREATE TABLE ConsolidationEntries (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ConsolidationRunId INT NOT NULL,
    CompanyId INT NOT NULL,
    AccountId INT NOT NULL,
    LocalAmount DECIMAL(18,2) NOT NULL,
    ConsolidatedAmount DECIMAL(18,2) NOT NULL,
    LocalCurrency NVARCHAR(3) NOT NULL,
    ConsolidatedCurrency NVARCHAR(3) NOT NULL,
    ExchangeRate DECIMAL(18,6) DEFAULT 1,
    EntryDate DATE NOT NULL,
    Description NVARCHAR(500) NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_ConsolidationEntries_Run FOREIGN KEY (ConsolidationRunId) REFERENCES ConsolidationRuns(Id),
    CONSTRAINT FK_ConsolidationEntries_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id),
    CONSTRAINT FK_ConsolidationEntries_Account FOREIGN KEY (AccountId) REFERENCES ChartOfAccounts(Id)
);
GO

-- IntercompanyEliminations table
CREATE TABLE IntercompanyEliminations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ConsolidationRunId INT NOT NULL,
    FromCompanyId INT NOT NULL,
    ToCompanyId INT NOT NULL,
    AccountId INT NOT NULL,
    EliminationAmount DECIMAL(18,2) NOT NULL,
    Currency NVARCHAR(3) NOT NULL DEFAULT 'LYD',
    Description NVARCHAR(500) NULL,
    EliminationDate DATE NOT NULL,
    SourceInvoiceId INT NULL,
    SourceSettlementId INT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_IntercompanyEliminations_Run FOREIGN KEY (ConsolidationRunId) REFERENCES ConsolidationRuns(Id),
    CONSTRAINT FK_IntercompanyEliminations_FromCompany FOREIGN KEY (FromCompanyId) REFERENCES Companies(Id),
    CONSTRAINT FK_IntercompanyEliminations_ToCompany FOREIGN KEY (ToCompanyId) REFERENCES Companies(Id),
    CONSTRAINT FK_IntercompanyEliminations_Account FOREIGN KEY (AccountId) REFERENCES ChartOfAccounts(Id)
);
GO

-- CurrencyRates table
CREATE TABLE CurrencyRates (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FromCurrency NVARCHAR(3) NOT NULL,
    ToCurrency NVARCHAR(3) NOT NULL,
    ExchangeRate DECIMAL(18,6) NOT NULL,
    RateDate DATE NOT NULL,
    EffectiveDate DATETIME2 NULL,
    ExpiryDate DATETIME2 NULL,
    Source NVARCHAR(100) NULL,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT UQ_CurrencyRate_Date UNIQUE (FromCurrency, ToCurrency, RateDate)
);
GO

-- BankStatements table
CREATE TABLE BankStatements (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BankAccountId INT NOT NULL,
    StatementDate DATE NOT NULL,
    OpeningBalance DECIMAL(18,2) NOT NULL,
    ClosingBalance DECIMAL(18,2) NOT NULL,
    StatementFile NVARCHAR(500) NULL,
    IsReconciled BIT DEFAULT 0,
    ReconciledBy INT NULL,
    ReconciledDate DATETIME2 NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_BankStatements_BankAccount FOREIGN KEY (BankAccountId) REFERENCES BankAccounts(Id),
    CONSTRAINT FK_BankStatements_ReconciledBy FOREIGN KEY (ReconciledBy) REFERENCES Users(Id)
);
GO

-- ProjectBudgets table
CREATE TABLE ProjectBudgets (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ProjectId INT NOT NULL,
    BudgetType INT NOT NULL DEFAULT 0, -- Initial = 0, Revised = 1, Final = 2
    BudgetYear INT NOT NULL,
    BudgetMonth INT NULL,
    AccountId INT NOT NULL,
    BudgetAmount DECIMAL(18,2) NOT NULL,
    ActualAmount DECIMAL(18,2) DEFAULT 0,
    Variance AS (BudgetAmount - ActualAmount),
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_ProjectBudgets_Project FOREIGN KEY (ProjectId) REFERENCES Projects(Id),
    CONSTRAINT FK_ProjectBudgets_Account FOREIGN KEY (AccountId) REFERENCES ChartOfAccounts(Id)
);
GO

-- CostAllocations table
CREATE TABLE CostAllocations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AllocationCode NVARCHAR(50) NOT NULL UNIQUE,
    AllocationName NVARCHAR(200) NOT NULL,
    SourceCompanyId INT NOT NULL,
    AllocationType INT NOT NULL DEFAULT 0, -- Direct = 0, Indirect = 1, Overhead = 2, Administrative = 3
    AllocationMethod INT NOT NULL DEFAULT 0, -- Percentage = 0, FixedAmount = 1, ActivityBased = 2, HeadCount = 3
    TotalAmount DECIMAL(18,2) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NULL,
    AllocationStatus INT NOT NULL DEFAULT 0, -- Active = 0, Completed = 1, Cancelled = 2
    JournalId INT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_CostAllocations_SourceCompany FOREIGN KEY (SourceCompanyId) REFERENCES Companies(Id),
    CONSTRAINT FK_CostAllocations_Journal FOREIGN KEY (JournalId) REFERENCES GeneralJournals(Id)
);
GO

-- CostAllocationDetails table
CREATE TABLE CostAllocationDetails (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AllocationId INT NOT NULL,
    TargetCompanyId INT NULL,
    ProjectId INT NULL,
    CostCenterId INT NULL,
    AllocationPercentage DECIMAL(5,2) NULL,
    AllocationAmount DECIMAL(18,2) NOT NULL,
    Description NVARCHAR(500) NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_CostAllocationDetails_Allocation FOREIGN KEY (AllocationId) REFERENCES CostAllocations(Id),
    CONSTRAINT FK_CostAllocationDetails_TargetCompany FOREIGN KEY (TargetCompanyId) REFERENCES Companies(Id),
    CONSTRAINT FK_CostAllocationDetails_Project FOREIGN KEY (ProjectId) REFERENCES Projects(Id),
    CONSTRAINT FK_CostAllocationDetails_CostCenter FOREIGN KEY (CostCenterId) REFERENCES CostCenters(Id)
);
GO

-- ProjectProvisions table
CREATE TABLE ProjectProvisions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ProjectId INT NOT NULL,
    ProvisionType INT NOT NULL DEFAULT 0, -- Risk = 0, Warranty = 1, Completion = 2, Legal = 3, Tax = 4, Environmental = 5
    ProvisionAmount DECIMAL(18,2) NOT NULL,
    ProvisionDate DATE NOT NULL,
    ExpectedUtilization DECIMAL(18,2) DEFAULT 0,
    ActualUtilization DECIMAL(18,2) DEFAULT 0,
    Description NVARCHAR(500) NULL,
    JournalId INT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_ProjectProvisions_Project FOREIGN KEY (ProjectId) REFERENCES Projects(Id),
    CONSTRAINT FK_ProjectProvisions_Journal FOREIGN KEY (JournalId) REFERENCES GeneralJournals(Id)
);
GO

-- IntercompanySettlements table
CREATE TABLE IntercompanySettlements (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    SettlementNumber NVARCHAR(50) NOT NULL UNIQUE,
    FromCompanyId INT NOT NULL,
    ToCompanyId INT NOT NULL,
    SettlementDate DATE NOT NULL,
    SettlementAmount DECIMAL(18,2) NOT NULL,
    SettlementType INT NOT NULL DEFAULT 0, -- Cash = 0, Journal = 1, Netting = 2, Offset = 3
    Description NVARCHAR(500) NULL,
    SettlementStatus INT NOT NULL DEFAULT 0, -- Pending = 0, Approved = 1, Completed = 2, Cancelled = 3
    JournalId INT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_IntercompanySettlements_FromCompany FOREIGN KEY (FromCompanyId) REFERENCES Companies(Id),
    CONSTRAINT FK_IntercompanySettlements_ToCompany FOREIGN KEY (ToCompanyId) REFERENCES Companies(Id),
    CONSTRAINT FK_IntercompanySettlements_Journal FOREIGN KEY (JournalId) REFERENCES GeneralJournals(Id)
);
GO

-- FinancialPeriods table
CREATE TABLE FinancialPeriods (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PeriodName NVARCHAR(100) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    PeriodStatus INT NOT NULL DEFAULT 0, -- Open = 0, Closed = 1, Locked = 2
    CompanyId INT NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_FinancialPeriods_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id),
    CONSTRAINT CHK_FinancialPeriods_Date CHECK (StartDate <= EndDate)
);
GO

-- ClosingEntries table
CREATE TABLE ClosingEntries (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PeriodId INT NOT NULL,
    ClosingDate DATE NOT NULL,
    ClosingJournalId INT NOT NULL,
    ClosingType INT NOT NULL DEFAULT 0, -- Monthly = 0, Yearly = 1, Interim = 2
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_ClosingEntries_Period FOREIGN KEY (PeriodId) REFERENCES FinancialPeriods(Id),
    CONSTRAINT FK_ClosingEntries_Journal FOREIGN KEY (ClosingJournalId) REFERENCES GeneralJournals(Id)
);
GO

-- LeaveRequests table
CREATE TABLE LeaveRequests (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId INT NOT NULL,
    LeaveType INT NOT NULL DEFAULT 0, -- Annual = 0, Sick = 1, Maternity = 2, etc.
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    DaysRequested DECIMAL(5,2) NOT NULL,
    Status INT NOT NULL DEFAULT 0, -- Pending = 0, Approved = 1, Rejected = 2, etc.
    Reason NVARCHAR(500) NULL,
    ApproverComments NVARCHAR(500) NULL,
    ApprovedDate DATETIME2 NULL,
    EmployeeComments NVARCHAR(500) NULL,
    EmployeeAckDate DATETIME2 NULL,
    ApproverId INT NULL,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_LeaveRequests_Employee FOREIGN KEY (EmployeeId) REFERENCES Employees(Id),
    CONSTRAINT FK_LeaveRequests_Approver FOREIGN KEY (ApproverId) REFERENCES Employees(Id),
    CONSTRAINT CHK_LeaveRequests_Date CHECK (StartDate <= EndDate)
);
GO

-- LeaveBalances table
CREATE TABLE LeaveBalances (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId INT NOT NULL,
    Year INT NOT NULL,
    LeaveType INT NOT NULL, -- Annual = 0, Sick = 1, Maternity = 2, etc.
    EntitledDays DECIMAL(5,2) NOT NULL,
    UsedDays DECIMAL(5,2) DEFAULT 0,
    RemainingDays AS (EntitledDays - UsedDays),
    LastUpdated DATETIME2 DEFAULT GETUTCDATE(),
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_LeaveBalances_Employee FOREIGN KEY (EmployeeId) REFERENCES Employees(Id),
    CONSTRAINT UQ_LeaveBalance UNIQUE (EmployeeId, Year, LeaveType)
);
GO

-- PaymentBatches table
CREATE TABLE PaymentBatches (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BatchNumber NVARCHAR(50) NOT NULL UNIQUE,
    BatchName NVARCHAR(200) NOT NULL,
    BatchDate DATETIME2 DEFAULT GETUTCDATE(),
    PaymentMethod INT NOT NULL DEFAULT 0, -- Cash = 0, Check = 1, BankTransfer = 2, etc.
    Priority INT NOT NULL DEFAULT 1, -- Low = 0, Normal = 1, High = 2, Urgent = 3
    CompanyId INT NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    TotalPayments INT NOT NULL,
    Status INT NOT NULL DEFAULT 0, -- Draft = 0, PendingApproval = 1, Approved = 2, etc.
    ApprovedDate DATETIME2 NULL,
    ApprovedBy NVARCHAR(MAX) NULL,
    ProcessedBy NVARCHAR(MAX) NULL,
    ProcessedDate DATETIME2 NULL,
    CancelledBy NVARCHAR(MAX) NULL,
    CancelledDate DATETIME2 NULL,
    CancellationReason NVARCHAR(500) NULL,
    Notes NVARCHAR(500) NULL,
    BankAccountId INT NULL,
    BeneficiaryBankName NVARCHAR(200) NULL,
    BeneficiaryAccountNumber NVARCHAR(50) NULL,
    BeneficiaryAccountName NVARCHAR(200) NULL,
    ProcessedPayments INT DEFAULT 0,
    FailedPayments INT DEFAULT 0,
    ProcessedAmount DECIMAL(18,2) DEFAULT 0,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_PaymentBatches_Company FOREIGN KEY (CompanyId) REFERENCES Companies(Id),
    CONSTRAINT FK_PaymentBatches_BankAccount FOREIGN KEY (BankAccountId) REFERENCES BankAccounts(Id)
);
GO