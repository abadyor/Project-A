-- Drop and recreate SecurityEvents table with correct schema
IF EXISTS (SELECT * FROM sysobjects WHERE name='SecurityEvents' AND xtype='U')
BEGIN
    DROP TABLE [dbo].[SecurityEvents];
END

-- Create SecurityEvents table
CREATE TABLE [dbo].[SecurityEvents](
    [Id] [int] IDENTITY(1,1) NOT NULL,
    [EventType] [int] NOT NULL,
    [Severity] [int] NOT NULL DEFAULT 0,
    [UserId] [nvarchar](450) NULL,
    [UserName] [nvarchar](256) NULL,
    [CompanyId] [int] NULL,
    [IPAddress] [nvarchar](45) NOT NULL,
    [UserAgent] [nvarchar](500) NULL,
    [SessionId] [nvarchar](100) NULL,
    [Description] [nvarchar](1000) NOT NULL,
    [Details] [nvarchar](max) NULL,
    [EventTime] [datetime2](7) NOT NULL,
    [Location] [nvarchar](200) NULL,
    [RiskScore] [int] NOT NULL DEFAULT 0,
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
);

-- Drop and recreate AuditEntries table with correct schema
IF EXISTS (SELECT * FROM sysobjects WHERE name='AuditEntries' AND xtype='U')
BEGIN
    DROP TABLE [dbo].[AuditEntries];
END

CREATE TABLE [dbo].[AuditEntries](
    [Id] [int] IDENTITY(1,1) NOT NULL,
    [TableName] [nvarchar](100) NOT NULL,
    [RecordId] [nvarchar](50) NOT NULL,
    [Action] [int] NOT NULL,
    [UserId] [nvarchar](450) NULL,
    [UserName] [nvarchar](256) NULL,
    [CompanyId] [int] NULL,
    [OldValues] [nvarchar](max) NULL,
    [NewValues] [nvarchar](max) NULL,
    [ChangedColumns] [nvarchar](max) NULL,
    [Timestamp] [datetime2](7) NOT NULL,
    [IPAddress] [nvarchar](45) NOT NULL,
    [UserAgent] [nvarchar](500) NULL,
    [SessionId] [nvarchar](100) NULL,
    [TransactionId] [nvarchar](100) NULL,
    [CorrelationId] [nvarchar](100) NULL,
    [Module] [nvarchar](100) NULL,
    [SubModule] [nvarchar](100) NULL,
    [ActionDetails] [nvarchar](500) NULL,
    [Severity] [int] NOT NULL DEFAULT 0,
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
);

-- Create indexes
CREATE NONCLUSTERED INDEX [IX_SecurityEvents_EventType_EventTime] ON [dbo].[SecurityEvents]
([EventType] ASC, [EventTime] DESC);

CREATE NONCLUSTERED INDEX [IX_AuditEntries_TableName_RecordId_Timestamp] ON [dbo].[AuditEntries]
([TableName] ASC, [RecordId] ASC, [Timestamp] DESC);

CREATE NONCLUSTERED INDEX [IX_AuditEntries_CompanyId_Timestamp] ON [dbo].[AuditEntries]
([CompanyId] ASC, [Timestamp] DESC);

-- Insert sample data
INSERT INTO [dbo].[SecurityEvents] ([EventType], [UserId], [UserName], [IPAddress], [UserAgent], [Description], [Severity], [EventTime])
VALUES
(0, 'system', 'System', '127.0.0.1', 'System', 'App started', 0, GETUTCDATE()),
(1, 'system', 'System', '127.0.0.1', 'System', 'DB migrated', 0, GETUTCDATE());

INSERT INTO [dbo].[AuditEntries] ([TableName], [RecordId], [Action], [UserId], [UserName], [Timestamp], [IPAddress], [UserAgent])
VALUES
('System', '0', 0, 'system', 'System', GETUTCDATE(), '127.0.0.1', 'System'),
('Database', '0', 1, 'system', 'System', GETUTCDATE(), '127.0.0.1', 'System');

PRINT 'Security tables recreated successfully!';