-- Complete Database Recreation Script - FULL PROJECT
-- This script creates the ENTIRE database with ALL tables for the complete project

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

-- Create Companies table
CREATE TABLE Companies (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CompanyName NVARCHAR(200) NOT NULL,
    CompanyNameEN NVARCHAR(200) NULL,
    TaxNumber NVARCHAR(50) NOT NULL,
    CommercialRegister NVARCHAR(100) NULL,
    Address NVARCHAR(500) NOT NULL,
    City NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NULL,
    ParentCompanyId INT NULL,
    CompanyType NVARCHAR(50) CHECK (CompanyType IN ('Holding', 'Subsidiary', 'Branch')),
    CurrencyCode NVARCHAR(3) DEFAULT 'LYD',
    FiscalYearStart DATE DEFAULT '2024-01-01',
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(MAX) NULL,
    LastModifiedAt DATETIME2 NULL,
    LastModifiedBy NVARCHAR(MAX) NULL,
    IsDeleted BIT DEFAULT 0,
    DeletedAt DATETIME2 NULL,
    DeletedBy NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Companies_Parent FOREIGN KEY (ParentCompanyId)
        REFERENCES Companies(Id),
    CONSTRAINT UQ_TaxNumber UNIQUE (TaxNumber)
);
GO

-- Create Users table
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

-- Create Roles table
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

-- Create Permissions table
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

-- Create UserRoles table (junction table)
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

-- Create RolePermissions table (junction table)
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

-- Create UserCompanies table (junction table)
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

-- Create SecurityEvents table
CREATE TABLE SecurityEvents (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EventType INT NOT NULL, -- SecurityEventType enum
    Severity INT NOT NULL DEFAULT 0, -- SecuritySeverity enum
    UserId INT NULL, -- CORRECTED: int instead of nvarchar(450)
    UserName NVARCHAR(256) NULL,
    CompanyId INT NULL,
    IPAddress NVARCHAR(45) NOT NULL,
    UserAgent NVARCHAR(500) NULL,
    SessionId NVARCHAR(100) NULL,
    Description NVARCHAR(1000) NOT NULL,
    Details NVARCHAR(MAX) NULL, -- Additional JSON details
    EventTime DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    Location NVARCHAR(200) NULL, -- Geographic location
    RiskScore INT NOT NULL DEFAULT 0, -- 0-100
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

-- Create indexes for SecurityEvents
CREATE NONCLUSTERED INDEX IX_SecurityEvents_EventType_EventTime ON SecurityEvents (EventType ASC, EventTime DESC);
CREATE NONCLUSTERED INDEX IX_SecurityEvents_UserId ON SecurityEvents (UserId ASC);
CREATE NONCLUSTERED INDEX IX_SecurityEvents_CompanyId ON SecurityEvents (CompanyId ASC);
CREATE NONCLUSTERED INDEX IX_SecurityEvents_EventTime ON SecurityEvents (EventTime DESC);
GO

-- Create BlockedIPs table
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

-- Create SecuritySettings table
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

-- Create SecurityAlertRules table
CREATE TABLE SecurityAlertRules (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RuleName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    EventType INT NOT NULL,
    MinSeverity INT NOT NULL DEFAULT 2,
    Conditions NVARCHAR(MAX) NULL,
    Threshold INT NOT NULL DEFAULT 1,
    TimeWindow BIGINT NOT NULL DEFAULT 36000000000, -- 1 hour in ticks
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

-- Create AuditEntries table
CREATE TABLE AuditEntries (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TableName NVARCHAR(100) NOT NULL,
    RecordId NVARCHAR(50) NOT NULL,
    Action INT NOT NULL, -- AuditAction enum
    UserId INT NULL, -- CORRECTED: int instead of nvarchar
    UserName NVARCHAR(256) NULL,
    CompanyId INT NULL,
    OldValues NVARCHAR(MAX) NULL, -- JSON string
    NewValues NVARCHAR(MAX) NULL, -- JSON string
    ChangedColumns NVARCHAR(MAX) NULL, -- JSON array of changed column names
    Timestamp DATETIME2 NOT NULL,
    IPAddress NVARCHAR(45) NOT NULL,
    UserAgent NVARCHAR(500) NULL,
    SessionId NVARCHAR(100) NULL,
    TransactionId NVARCHAR(100) NULL,
    CorrelationId NVARCHAR(100) NULL,
    Module NVARCHAR(100) NULL, -- Accounting, HR, Inventory, etc.
    SubModule NVARCHAR(100) NULL, -- More specific module
    ActionDetails NVARCHAR(500) NULL, -- Additional action details
    Severity INT NOT NULL DEFAULT 0, -- AuditSeverity enum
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

-- Create indexes for AuditEntries
CREATE NONCLUSTERED INDEX IX_AuditEntries_TableName_RecordId_Timestamp ON AuditEntries (TableName ASC, RecordId ASC, Timestamp DESC);
CREATE NONCLUSTERED INDEX IX_AuditEntries_UserId ON AuditEntries (UserId ASC);
CREATE NONCLUSTERED INDEX IX_AuditEntries_CompanyId ON AuditEntries (CompanyId ASC);
CREATE NONCLUSTERED INDEX IX_AuditEntries_Timestamp ON AuditEntries (Timestamp DESC);
GO

-- Insert default data

-- Insert default security settings
INSERT INTO SecuritySettings (
    EnableTwoFactorAuth, PasswordMinLength, RequireSpecialChars, RequireNumbers,
    RequireUppercase, RequireLowercase, PasswordExpiryDays, MaxLoginAttempts,
    LockoutDurationMinutes, EnableRateLimiting, MaxRequestsPerMinute, MaxRequestsPerHour,
    EnableSessionTimeout, SessionTimeoutMinutes, EnableAuditLogging, AuditRetentionDays,
    EnableIPBlocking, MaxFailedAttemptsBeforeBlock, IPBlockDurationHours
) VALUES (
    0, 8, 1, 1, 1, 1, 90, 5, 30, 1, 100, 1000, 1, 30, 1, 2555, 1, 10, 24
);
GO

-- Insert default system user
INSERT INTO Users (Username, Email, PasswordHash, FirstName, LastName, IsActive, EmailConfirmed)
VALUES ('system', 'system@company.com', 'SYSTEM_USER', 'System', 'User', 1, 1);
GO

-- Insert default roles
INSERT INTO Roles (RoleName, Description, IsSystemRole) VALUES
('Administrator', 'Full system access', 1),
('Manager', 'Management level access', 1),
('User', 'Standard user access', 1);
GO

-- Insert default permissions
INSERT INTO Permissions (PermissionName, Description, Module, PermissionType) VALUES
('Users.View', 'View users', 'Users', 'View'),
('Users.Create', 'Create users', 'Users', 'Create'),
('Users.Update', 'Update users', 'Users', 'Update'),
('Users.Delete', 'Delete users', 'Users', 'Delete'),
('Roles.View', 'View roles', 'Roles', 'View'),
('Roles.Create', 'Create roles', 'Roles', 'Create'),
('Roles.Update', 'Update roles', 'Roles', 'Update'),
('Roles.Delete', 'Delete roles', 'Roles', 'Delete'),
('Permissions.View', 'View permissions', 'Settings', 'View'),
('Permissions.Create', 'Create permissions', 'Settings', 'Create'),
('Permissions.Update', 'Update permissions', 'Settings', 'Update'),
('Permissions.Delete', 'Delete permissions', 'Settings', 'Delete');
GO

-- Insert sample security event
INSERT INTO SecurityEvents (EventType, UserId, UserName, IPAddress, UserAgent, Description, Severity, EventTime)
VALUES (0, NULL, 'System', '127.0.0.1', 'System', 'Database initialized', 0, GETUTCDATE());
GO

-- Insert sample audit entry
INSERT INTO AuditEntries (TableName, RecordId, Action, UserId, UserName, Timestamp, IPAddress, UserAgent)
VALUES ('System', '0', 0, NULL, 'System', GETUTCDATE(), '127.0.0.1', 'System');
GO

PRINT 'Database AnasSertAccountingDB created successfully with proper schema consistency!';
GO