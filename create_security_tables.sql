-- Create SecurityEvents table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SecurityEvents' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[SecurityEvents](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [EventType] [int] NOT NULL, -- SecurityEventType enum
        [Severity] [int] NOT NULL DEFAULT 0, -- SecuritySeverity enum
        [UserId] [nvarchar](450) NULL,
        [UserName] [nvarchar](256) NULL,
        [CompanyId] [int] NULL,
        [IPAddress] [nvarchar](45) NOT NULL,
        [UserAgent] [nvarchar](500) NULL,
        [SessionId] [nvarchar](100) NULL,
        [Description] [nvarchar](1000) NOT NULL,
        [Details] [nvarchar](max) NULL, -- Additional JSON details
        [EventTime] [datetime2](7) NOT NULL,
        [Location] [nvarchar](200) NULL, -- Geographic location
        [RiskScore] [int] NOT NULL DEFAULT 0, -- 0-100
        [IsBlocked] [bit] NOT NULL DEFAULT 0,
        [BlockReason] [nvarchar](500) NULL,
        [AlertSent] [bit] NOT NULL DEFAULT 0,
        [AlertSentTime] [datetime2](7) NULL,
        [ResponseAction] [nvarchar](500) NULL,
        [CorrelationId] [nvarchar](100) NULL,
        [RelatedEventId] [nvarchar](100) NULL,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](max) NULL,
        [LastModifiedAt] [datetime2](7) NULL,
        [LastModifiedBy] [nvarchar](max) NULL,
        [IsDeleted] [bit] NOT NULL DEFAULT 0,
        [DeletedAt] [datetime2](7) NULL,
        [DeletedBy] [nvarchar](max) NULL,
        CONSTRAINT [PK_SecurityEvents] PRIMARY KEY CLUSTERED ([Id] ASC)
        WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
END
GO

-- Create AuditEntries table with all required columns
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='AuditEntries' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[AuditEntries](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [TableName] [nvarchar](100) NOT NULL,
        [RecordId] [nvarchar](50) NOT NULL,
        [Action] [int] NOT NULL, -- AuditAction enum
        [UserId] [nvarchar](450) NULL,
        [UserName] [nvarchar](256) NULL,
        [CompanyId] [int] NULL,
        [OldValues] [nvarchar](max) NULL, -- JSON string
        [NewValues] [nvarchar](max) NULL, -- JSON string
        [ChangedColumns] [nvarchar](max) NULL, -- JSON array of changed column names
        [Timestamp] [datetime2](7) NOT NULL,
        [IPAddress] [nvarchar](45) NOT NULL,
        [UserAgent] [nvarchar](500) NULL,
        [SessionId] [nvarchar](100) NULL,
        [TransactionId] [nvarchar](100) NULL,
        [CorrelationId] [nvarchar](100) NULL,
        [Module] [nvarchar](100) NULL, -- Accounting, HR, Inventory, etc.
        [SubModule] [nvarchar](100) NULL, -- More specific module
        [ActionDetails] [nvarchar](500) NULL, -- Additional action details
        [Severity] [int] NOT NULL DEFAULT 0, -- AuditSeverity enum
        [IsSensitive] [bit] NOT NULL DEFAULT 0,
        [IsArchived] [bit] NOT NULL DEFAULT 0,
        [RetentionDate] [datetime2](7) NULL,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](max) NULL,
        [LastModifiedAt] [datetime2](7) NULL,
        [LastModifiedBy] [nvarchar](max) NULL,
        [IsDeleted] [bit] NOT NULL DEFAULT 0,
        [DeletedAt] [datetime2](7) NULL,
        [DeletedBy] [nvarchar](max) NULL,
        CONSTRAINT [PK_AuditEntries] PRIMARY KEY CLUSTERED ([Id] ASC)
        WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
END
GO

-- Create basic indexes for better performance (excluding nvarchar(max) columns)
CREATE NONCLUSTERED INDEX [IX_SecurityEvents_EventType_EventTime] ON [dbo].[SecurityEvents]
([EventType] ASC, [EventTime] DESC)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_AuditEntries_TableName_RecordId_Timestamp] ON [dbo].[AuditEntries]
([TableName] ASC, [RecordId] ASC, [Timestamp] DESC)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_AuditEntries_CompanyId_Timestamp] ON [dbo].[AuditEntries]
([CompanyId] ASC, [Timestamp] DESC)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO

-- Create SecurityAlertRules table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SecurityAlertRules' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[SecurityAlertRules](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [RuleName] [nvarchar](200) NOT NULL,
        [Description] [nvarchar](1000) NOT NULL,
        [EventType] [int] NOT NULL,
        [MinSeverity] [int] NOT NULL DEFAULT 2,
        [Conditions] [nvarchar](max) NULL,
        [Threshold] [int] NOT NULL DEFAULT 1,
        [TimeWindow] [bigint] NOT NULL DEFAULT 36000000000, -- 1 hour in ticks
        [IsActive] [bit] NOT NULL DEFAULT 1,
        [Recipients] [nvarchar](max) NULL,
        [Actions] [nvarchar](max) NULL,
        [CreatedDate] [datetime2](7) NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](max) NULL,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT GETUTCDATE(),
        [LastModifiedAt] [datetime2](7) NULL,
        [LastModifiedBy] [nvarchar](max) NULL,
        [IsDeleted] [bit] NOT NULL DEFAULT 0,
        [DeletedAt] [datetime2](7) NULL,
        [DeletedBy] [nvarchar](max) NULL,
        CONSTRAINT [PK_SecurityAlertRules] PRIMARY KEY CLUSTERED ([Id] ASC)
    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
END
GO

-- Create SecuritySettings table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SecuritySettings' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[SecuritySettings](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [EnableTwoFactorAuth] [bit] NOT NULL DEFAULT 0,
        [PasswordMinLength] [int] NOT NULL DEFAULT 8,
        [RequireSpecialChars] [bit] NOT NULL DEFAULT 1,
        [RequireNumbers] [bit] NOT NULL DEFAULT 1,
        [RequireUppercase] [bit] NOT NULL DEFAULT 1,
        [RequireLowercase] [bit] NOT NULL DEFAULT 1,
        [PasswordExpiryDays] [int] NOT NULL DEFAULT 90,
        [MaxLoginAttempts] [int] NOT NULL DEFAULT 5,
        [LockoutDurationMinutes] [int] NOT NULL DEFAULT 30,
        [EnableRateLimiting] [bit] NOT NULL DEFAULT 1,
        [MaxRequestsPerMinute] [int] NOT NULL DEFAULT 100,
        [MaxRequestsPerHour] [int] NOT NULL DEFAULT 1000,
        [EnableSessionTimeout] [bit] NOT NULL DEFAULT 1,
        [SessionTimeoutMinutes] [int] NOT NULL DEFAULT 30,
        [EnableAuditLogging] [bit] NOT NULL DEFAULT 1,
        [AuditRetentionDays] [int] NOT NULL DEFAULT 2555,
        [EnableIPBlocking] [bit] NOT NULL DEFAULT 1,
        [MaxFailedAttemptsBeforeBlock] [int] NOT NULL DEFAULT 10,
        [IPBlockDurationHours] [int] NOT NULL DEFAULT 24,
        [LastModified] [datetime2](7) NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] [nvarchar](max) NULL,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT GETUTCDATE(),
        [LastModifiedAt] [datetime2](7) NULL,
        [LastModifiedBy] [nvarchar](max) NULL,
        [IsDeleted] [bit] NOT NULL DEFAULT 0,
        [DeletedAt] [datetime2](7) NULL,
        [DeletedBy] [nvarchar](max) NULL,
        CONSTRAINT [PK_SecuritySettings] PRIMARY KEY CLUSTERED ([Id] ASC)
    ) ON [PRIMARY]
END
GO

-- Create BlockedIPs table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='BlockedIPs' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[BlockedIPs](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [IPAddress] [nvarchar](45) NOT NULL,
        [Reason] [nvarchar](1000) NOT NULL,
        [BlockedDate] [datetime2](7) NOT NULL DEFAULT GETUTCDATE(),
        [UnblockDate] [datetime2](7) NULL,
        [BlockedBy] [nvarchar](max) NULL,
        [RelatedEventId] [nvarchar](100) NULL,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT GETUTCDATE(),
        [LastModifiedAt] [datetime2](7) NULL,
        [LastModifiedBy] [nvarchar](max) NULL,
        [IsDeleted] [bit] NOT NULL DEFAULT 0,
        [DeletedAt] [datetime2](7) NULL,
        [DeletedBy] [nvarchar](max) NULL,
        CONSTRAINT [PK_BlockedIPs] PRIMARY KEY CLUSTERED ([Id] ASC)
    ) ON [PRIMARY]
END
GO

-- Insert sample data (shortened to avoid truncation)
INSERT INTO [dbo].[SecurityEvents] ([EventType], [UserId], [UserName], [IPAddress], [UserAgent], [Description], [Severity], [EventTime])
VALUES
(0, 'system', 'System', '127.0.0.1', 'System', 'App started', 0, GETUTCDATE()),
(1, 'system', 'System', '127.0.0.1', 'System', 'DB migrated', 0, GETUTCDATE())
GO

INSERT INTO [dbo].[AuditEntries] ([TableName], [RecordId], [Action], [UserId], [UserName], [Timestamp], [IPAddress], [UserAgent])
VALUES
('System', '0', 0, 'system', 'System', GETUTCDATE(), '127.0.0.1', 'System'),
('Database', '0', 1, 'system', 'System', GETUTCDATE(), '127.0.0.1', 'System')
GO

-- Insert default security settings
INSERT INTO [dbo].[SecuritySettings] ([EnableTwoFactorAuth], [PasswordMinLength], [RequireSpecialChars], [RequireNumbers], [RequireUppercase], [RequireLowercase], [PasswordExpiryDays], [MaxLoginAttempts], [LockoutDurationMinutes], [EnableRateLimiting], [MaxRequestsPerMinute], [MaxRequestsPerHour], [EnableSessionTimeout], [SessionTimeoutMinutes], [EnableAuditLogging], [AuditRetentionDays], [EnableIPBlocking], [MaxFailedAttemptsBeforeBlock], [IPBlockDurationHours])
VALUES (0, 8, 1, 1, 1, 1, 90, 5, 30, 1, 100, 1000, 1, 30, 1, 2555, 1, 10, 24)
GO