-- Create BankReconciliations table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='BankReconciliations' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[BankReconciliations](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [BankAccountId] [int] NOT NULL,
        [BookBalance] [decimal](18, 2) NOT NULL,
        [StatementBalance] [decimal](18, 2) NOT NULL,
        [StatementDate] [datetime2](7) NOT NULL,
        [ReconciledBy] [nvarchar](max) NULL,
        [ReconciledDate] [datetime2](7) NULL,
        [Status] [int] NOT NULL DEFAULT 0, -- ReconciliationStatus enum
        [Notes] [nvarchar](1000) NULL,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](max) NULL,
        [LastModifiedAt] [datetime2](7) NULL,
        [LastModifiedBy] [nvarchar](max) NULL,
        [IsDeleted] [bit] NOT NULL DEFAULT 0,
        [DeletedAt] [datetime2](7) NULL,
        [DeletedBy] [nvarchar](max) NULL,
        CONSTRAINT [PK_BankReconciliations] PRIMARY KEY CLUSTERED ([Id] ASC)
    ) ON [PRIMARY]
END
GO

-- Create BankReconciliationItems table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='BankReconciliationItems' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[BankReconciliationItems](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [BankReconciliationId] [int] NOT NULL,
        [TransactionId] [int] NULL,
        [TransactionType] [int] NOT NULL, -- BankTransactionType enum
        [Amount] [decimal](18, 2) NOT NULL,
        [Description] [nvarchar](500) NOT NULL,
        [TransactionDate] [datetime2](7) NOT NULL,
        [IsReconciled] [bit] NOT NULL DEFAULT 0,
        [Notes] [nvarchar](500) NULL,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT GETUTCDATE(),
        [CreatedBy] [nvarchar](max) NULL,
        [LastModifiedAt] [datetime2](7) NULL,
        [LastModifiedBy] [nvarchar](max) NULL,
        [IsDeleted] [bit] NOT NULL DEFAULT 0,
        [DeletedAt] [datetime2](7) NULL,
        [DeletedBy] [nvarchar](max) NULL,
        CONSTRAINT [PK_BankReconciliationItems] PRIMARY KEY CLUSTERED ([Id] ASC)
    ) ON [PRIMARY]
END
GO

-- Add foreign key constraint
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_BankReconciliationItems_BankReconciliations_BankReconciliationId')
BEGIN
    ALTER TABLE [dbo].[BankReconciliationItems] ADD CONSTRAINT [FK_BankReconciliationItems_BankReconciliations_BankReconciliationId]
        FOREIGN KEY ([BankReconciliationId]) REFERENCES [dbo].[BankReconciliations] ([Id]) ON DELETE CASCADE
END
GO

-- Create indexes
CREATE NONCLUSTERED INDEX [IX_BankReconciliationItems_BankReconciliationId] ON [dbo].[BankReconciliationItems]
([BankReconciliationId] ASC)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_BankReconciliations_BankAccountId] ON [dbo].[BankReconciliations]
([BankAccountId] ASC)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO