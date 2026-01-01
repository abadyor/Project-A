-- Enable foreign key constraints
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Use the database
USE [HoldingCompanyDB]
GO

-- Create Companies table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Companies' AND type = 'U')
BEGIN
    CREATE TABLE Companies (
        CompanyID INT PRIMARY KEY IDENTITY(1,1),
        CompanyName NVARCHAR(200) NOT NULL,
        CompanyNameEN NVARCHAR(200),
        TaxNumber NVARCHAR(50) NOT NULL,
        CommercialRegister NVARCHAR(100),
        Address NVARCHAR(500) NOT NULL,
        City NVARCHAR(100) NOT NULL,
        Phone NVARCHAR(20) NOT NULL,
        Email NVARCHAR(100),
        ParentCompanyID INT NULL,
        CompanyType NVARCHAR(50) CHECK (CompanyType IN ('Holding', 'Subsidiary', 'Branch')),
        CurrencyCode NVARCHAR(3) DEFAULT 'LYD',
        FiscalYearStart DATE DEFAULT '2024-01-01',
        IsActive BIT DEFAULT 1,
        CreatedDate DATETIME DEFAULT GETDATE(),
        CONSTRAINT FK_Companies_Parent FOREIGN KEY (ParentCompanyID) 
            REFERENCES Companies(CompanyID),
        CONSTRAINT UQ_TaxNumber UNIQUE (TaxNumber)
    );
    PRINT 'Table Companies created successfully.';
END
ELSE
    PRINT 'Table Companies already exists.';
GO

-- Create ChartOfAccounts table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ChartOfAccounts' AND type = 'U')
BEGIN
    CREATE TABLE ChartOfAccounts (
        AccountID INT PRIMARY KEY IDENTITY(1,1),
        AccountCode NVARCHAR(50) NOT NULL,
        AccountNameAR NVARCHAR(200) NOT NULL,
        AccountNameEN NVARCHAR(200),
        AccountType NVARCHAR(50) CHECK (AccountType IN ('Asset', 'Liability', 'Equity', 'Revenue', 'Expense')),
        AccountNature NVARCHAR(20) CHECK (AccountNature IN ('Debit', 'Credit')),
        ParentAccountID INT NULL,
        CompanyID INT NOT NULL,
        IsActive BIT DEFAULT 1,
        Level INT DEFAULT 1,
        Taxable BIT DEFAULT 0,
        CreatedDate DATETIME DEFAULT GETDATE(),
        CONSTRAINT FK_Accounts_Company FOREIGN KEY (CompanyID) 
            REFERENCES Companies(CompanyID),
        CONSTRAINT FK_Accounts_Parent FOREIGN KEY (ParentAccountID) 
            REFERENCES ChartOfAccounts(AccountID),
        CONSTRAINT UQ_AccountCode_Company UNIQUE (AccountCode, CompanyID)
    );
    PRINT 'Table ChartOfAccounts created successfully.';
END
ELSE
    PRINT 'Table ChartOfAccounts already exists.';
GO

-- Create Customers table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Customers' AND type = 'U')
BEGIN
    CREATE TABLE Customers (
        CustomerID INT PRIMARY KEY IDENTITY(1,1),
        CustomerCode NVARCHAR(50) NOT NULL UNIQUE,
        CustomerName NVARCHAR(200) NOT NULL,
        CustomerType NVARCHAR(50) CHECK (CustomerType IN ('Individual', 'Company', 'Government', 'Foreign')),
        TaxNumber NVARCHAR(50),
        TaxCardNumber NVARCHAR(50),
        CommercialRegister NVARCHAR(100),
        Address NVARCHAR(500),
        City NVARCHAR(100),
        Phone NVARCHAR(20),
        Email NVARCHAR(100),
        CompanyID INT NOT NULL,
        CreditLimit DECIMAL(18,2) DEFAULT 0,
        CurrentBalance DECIMAL(18,2) DEFAULT 0,
        PaymentTerms INT DEFAULT 30,
        IsActive BIT DEFAULT 1,
        CreatedDate DATETIME DEFAULT GETDATE(),
        CONSTRAINT FK_Customers_Company FOREIGN KEY (CompanyID) 
            REFERENCES Companies(CompanyID)
    );
    PRINT 'Table Customers created successfully.';
END
ELSE
    PRINT 'Table Customers already exists.';
GO

-- Create Suppliers table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Suppliers' AND type = 'U')
BEGIN
    CREATE TABLE Suppliers (
        SupplierID INT PRIMARY KEY IDENTITY(1,1),
        SupplierCode NVARCHAR(50) NOT NULL UNIQUE,
        SupplierName NVARCHAR(200) NOT NULL,
        SupplierType NVARCHAR(50) CHECK (SupplierType IN ('Local', 'International', 'Government')),
        TaxNumber NVARCHAR(50),
        TaxCardNumber NVARCHAR(50),
        CommercialRegister NVARCHAR(100),
        Address NVARCHAR(500),
        City NVARCHAR(100),
        Phone NVARCHAR(20),
        Email NVARCHAR(100),
        CompanyID INT NOT NULL,
        PaymentTerms INT DEFAULT 30,
        CurrentBalance DECIMAL(18,2) DEFAULT 0,
        BankDetails NVARCHAR(500),
        IsActive BIT DEFAULT 1,
        CreatedDate DATETIME DEFAULT GETDATE(),
        CONSTRAINT FK_Suppliers_Company FOREIGN KEY (CompanyID) 
            REFERENCES Companies(CompanyID)
    );
    PRINT 'Table Suppliers created successfully.';
END
ELSE
    PRINT 'Table Suppliers already exists.';
GO

-- Create Projects table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Projects' AND type = 'U')
BEGIN
    CREATE TABLE Projects (
        ProjectID INT PRIMARY KEY IDENTITY(1,1),
        ProjectCode NVARCHAR(50) NOT NULL UNIQUE,
        ProjectName NVARCHAR(200) NOT NULL,
        ProjectDescription NVARCHAR(1000),
        CustomerID INT NOT NULL,
        CompanyID INT NOT NULL,
        ContractNumber NVARCHAR(100) NOT NULL,
        ContractValue DECIMAL(18,2) NOT NULL,
        ContractDate DATE NOT NULL,
        StartDate DATE NOT NULL,
        EndDate DATE NOT NULL,
        ActualEndDate DATE NULL,
        ProjectStatus NVARCHAR(50) CHECK (ProjectStatus IN ('Pending', 'Active', 'OnHold', 'Completed', 'Cancelled', 'Suspended')),
        ProjectManager NVARCHAR(100),
        ProjectLocation NVARCHAR(500),
        TotalBudget DECIMAL(18,2) DEFAULT 0,
        ActualCost DECIMAL(18,2) DEFAULT 0,
        RetentionPercentage DECIMAL(5,2) DEFAULT 5,
        WarrantyPeriod INT DEFAULT 12,
        CreatedDate DATETIME DEFAULT GETDATE(),
        CONSTRAINT FK_Projects_Customer FOREIGN KEY (CustomerID) 
            REFERENCES Customers(CustomerID),
        CONSTRAINT FK_Projects_Company FOREIGN KEY (CompanyID) 
            REFERENCES Companies(CompanyID)
    );
    PRINT 'Table Projects created successfully.';
END
ELSE
    PRINT 'Table Projects already exists.';
GO

-- Create CostCenters table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CostCenters' AND type = 'U')
BEGIN
    CREATE TABLE CostCenters (
        CostCenterID INT PRIMARY KEY IDENTITY(1,1),
        CostCenterCode NVARCHAR(50) NOT NULL UNIQUE,
        CostCenterName NVARCHAR(200) NOT NULL,
        CostCenterType NVARCHAR(50) CHECK (CostCenterType IN ('Department', 'Project', 'Activity', 'Geographic', 'Administrative')),
        ParentCostCenterID INT NULL,
        CompanyID INT NOT NULL,
        ManagerID INT NULL,
        Budget DECIMAL(18,2) DEFAULT 0,
        IsActive BIT DEFAULT 1,
        CreatedDate DATETIME DEFAULT GETDATE(),
        CONSTRAINT FK_CostCenters_Company FOREIGN KEY (CompanyID) 
            REFERENCES Companies(CompanyID),
        CONSTRAINT FK_CostCenters_Parent FOREIGN KEY (ParentCostCenterID) 
            REFERENCES CostCenters(CostCenterID)
    );
    PRINT 'Table CostCenters created successfully.';
END
ELSE
    PRINT 'Table CostCenters already exists.';
GO
