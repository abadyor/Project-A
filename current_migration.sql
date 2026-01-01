BEGIN TRANSACTION;
DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CostAllocations]') AND [c].[name] = N'AllocationStatus');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [CostAllocations] DROP CONSTRAINT [' + @var0 + '];');
UPDATE [CostAllocations] SET [AllocationStatus] = 0 WHERE [AllocationStatus] IS NULL;
ALTER TABLE [CostAllocations] ALTER COLUMN [AllocationStatus] int NOT NULL;
ALTER TABLE [CostAllocations] ADD DEFAULT 0 FOR [AllocationStatus];

CREATE TABLE [ReportDefinitions] (
    [Id] int NOT NULL IDENTITY,
    [ReportCode] nvarchar(50) NOT NULL,
    [ReportNameAR] nvarchar(200) NOT NULL,
    [ReportNameEN] nvarchar(200) NULL,
    [ReportCategory] int NOT NULL,
    [ReportType] int NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [LastModifiedAt] datetime2 NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetime2 NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_ReportDefinitions] PRIMARY KEY ([Id])
);

CREATE TABLE [ReportHistories] (
    [Id] int NOT NULL IDENTITY,
    [ReportDefinitionId] int NOT NULL,
    [CompanyId] int NOT NULL,
    [UserId] nvarchar(max) NOT NULL,
    [ParametersJSON] nvarchar(max) NULL,
    [GeneratedDate] datetime2 NOT NULL,
    [FilePath] nvarchar(500) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [LastModifiedAt] datetime2 NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetime2 NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_ReportHistories] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ReportHistories_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [Companies] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ReportHistories_ReportDefinitions_ReportDefinitionId] FOREIGN KEY ([ReportDefinitionId]) REFERENCES [ReportDefinitions] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ReportParameters] (
    [Id] int NOT NULL IDENTITY,
    [ReportDefinitionId] int NOT NULL,
    [ParameterName] nvarchar(100) NOT NULL,
    [ParameterType] int NOT NULL,
    [ParameterLabelAR] nvarchar(200) NULL,
    [ParameterLabelEN] nvarchar(200) NULL,
    [IsRequired] bit NOT NULL,
    [DefaultValue] nvarchar(500) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [LastModifiedAt] datetime2 NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetime2 NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_ReportParameters] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ReportParameters_ReportDefinitions_ReportDefinitionId] FOREIGN KEY ([ReportDefinitionId]) REFERENCES [ReportDefinitions] ([Id]) ON DELETE CASCADE
);

CREATE UNIQUE INDEX [IX_ReportDefinitions_ReportCode] ON [ReportDefinitions] ([ReportCode]);

CREATE INDEX [IX_ReportHistories_CompanyId] ON [ReportHistories] ([CompanyId]);

CREATE INDEX [IX_ReportHistories_ReportDefinitionId] ON [ReportHistories] ([ReportDefinitionId]);

CREATE INDEX [IX_ReportParameters_ReportDefinitionId] ON [ReportParameters] ([ReportDefinitionId]);


INSERT INTO [ReportDefinitions] ([ReportCode], [ReportNameAR], [ReportNameEN], [ReportCategory], [ReportType], [IsActive], [CreatedDate], [CreatedAt], [IsDeleted])
VALUES
('TB', N'ميزان المراجعة', 'Trial Balance', 0, 0, 1, GETUTCDATE(), GETUTCDATE(), 0),
('IS', N'قائمة الدخل', 'Income Statement', 0, 0, 1, GETUTCDATE(), GETUTCDATE(), 0),
('BS', N'الميزانية العمومية', 'Balance Sheet', 0, 0, 1, GETUTCDATE(), GETUTCDATE(), 0),
('CF', N'قائمة التدفقات النقدية', 'Cash Flow Statement', 0, 0, 1, GETUTCDATE(), GETUTCDATE(), 0),
('CAR', N'كشف حساب العميل', 'Customer Account Report', 1, 1, 1, GETUTCDATE(), GETUTCDATE(), 0),
('CAR_AGING', N'تقرير أعمار ديون العملاء', 'Customer Aging Report', 1, 2, 1, GETUTCDATE(), GETUTCDATE(), 0),
('CUSTOMER_LEDGER', N'دفتر العملاء', 'Customer Ledger', 1, 1, 1, GETUTCDATE(), GETUTCDATE(), 0),
('SAR', N'كشف حساب المورد', 'Supplier Account Report', 2, 1, 1, GETUTCDATE(), GETUTCDATE(), 0),
('SUPPLIER_AGING', N'تقرير التزامات الموردين', 'Supplier Aging Report', 2, 2, 1, GETUTCDATE(), GETUTCDATE(), 0),
('SUPPLIER_PAYMENTS', N'تقرير المدفوعات للموردين', 'Supplier Payments Report', 2, 0, 1, GETUTCDATE(), GETUTCDATE(), 0),
('PERF', N'تقرير أداء المشاريع', 'Project Performance Report', 3, 2, 1, GETUTCDATE(), GETUTCDATE(), 0),
('PROJECT_COST', N'تكاليف المشروع مقابل الميزانية', 'Project Cost vs Budget', 3, 3, 1, GETUTCDATE(), GETUTCDATE(), 0),
('PROJECT_REVENUE', N'إيرادات ومصروفات المشروع', 'Project Revenue & Expenses', 3, 0, 1, GETUTCDATE(), GETUTCDATE(), 0),
('TAX_DECLARATION', N'الإقرار الضريبي', 'Tax Declaration', 4, 0, 1, GETUTCDATE(), GETUTCDATE(), 0),
('WITHHOLDING_TAX', N'الضرائب المقتطعة', 'Withholding Tax Report', 4, 1, 1, GETUTCDATE(), GETUTCDATE(), 0),
('INV_MOVEMENT', N'حركة المخزون', 'Inventory Movement Report', 5, 1, 1, GETUTCDATE(), GETUTCDATE(), 0),
('STOCK_CARD', N'بطاقة صنف المخزون', 'Stock Card Report', 5, 1, 1, GETUTCDATE(), GETUTCDATE(), 0),
('FIXED_ASSETS', N'سجل الأصول الثابتة', 'Fixed Assets Register', 6, 1, 1, GETUTCDATE(), GETUTCDATE(), 0),
('DEPRECIATION', N'تقرير الإهلاك', 'Depreciation Report', 6, 0, 1, GETUTCDATE(), GETUTCDATE(), 0),
('PAYROLL_SUMMARY', N'كشف الرواتب الشامل', 'Payroll Summary Report', 7, 0, 1, GETUTCDATE(), GETUTCDATE(), 0);



DECLARE @TB_ID INT = (SELECT [Id] FROM [ReportDefinitions] WHERE [ReportCode] = 'TB');
INSERT INTO [ReportParameters] ([ReportDefinitionId], [ParameterName], [ParameterType], [ParameterLabelAR], [IsRequired], [DefaultValue], [CreatedDate], [CreatedAt], [IsDeleted])
VALUES 
(@TB_ID, 'StartDate', 0, N'من تاريخ', 1, NULL, GETUTCDATE(), GETUTCDATE(), 0),
(@TB_ID, 'EndDate', 0, N'إلى تاريخ', 1, NULL, GETUTCDATE(), GETUTCDATE(), 0),
(@TB_ID, 'CompanyID', 3, N'الشركة', 1, NULL, GETUTCDATE(), GETUTCDATE(), 0);



CREATE PROCEDURE sp_TrialBalanceReport
    @CompanyID INT,
    @StartDate DATE,
    @EndDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        a.AccountCode, a.AccountNameAR, a.AccountNameEN, a.[Type] AS AccountType,
        ISNULL(SUM(CASE WHEN ed.DebitAmount > 0 THEN ed.DebitAmount ELSE 0 END), 0) AS TotalDebit,
        ISNULL(SUM(CASE WHEN ed.CreditAmount > 0 THEN ed.CreditAmount ELSE 0 END), 0) AS TotalCredit,
        ISNULL(SUM(CASE WHEN a.AccountNature = 0 THEN ed.DebitAmount - ed.CreditAmount ELSE ed.CreditAmount - ed.DebitAmount END), 0) AS Balance,
        CASE WHEN a.AccountNature = 0 THEN CASE WHEN ISNULL(SUM(ed.DebitAmount - ed.CreditAmount), 0) >= 0 THEN N'مدين' ELSE N'دائن' END
        ELSE CASE WHEN ISNULL(SUM(ed.CreditAmount - ed.DebitAmount), 0) >= 0 THEN N'دائن' ELSE N'مدين' END END AS BalanceType
    FROM [ChartOfAccounts] a
    LEFT JOIN [EntryDetails] ed ON a.Id = ed.AccountId
    LEFT JOIN [GeneralJournals] gj ON ed.JournalId = gj.Id
    WHERE a.CompanyId = @CompanyID AND gj.JournalDate BETWEEN @StartDate AND @EndDate AND gj.Posted = 1
    GROUP BY a.Id, a.AccountCode, a.AccountNameAR, a.AccountNameEN, a.[Type], a.AccountNature
    ORDER BY a.AccountCode;
END;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251220105351_AddReportingModule', N'9.0.0');

COMMIT;
GO

