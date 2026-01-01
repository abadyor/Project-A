BEGIN TRANSACTION;
DROP TABLE [ReportHistories];

DROP TABLE [ReportParameters];

DROP TABLE [ReportDefinitions];

DROP PROCEDURE IF EXISTS sp_TrialBalanceReport;

DROP PROCEDURE IF EXISTS sp_IncomeStatementReport;

DROP PROCEDURE IF EXISTS sp_BalanceSheetReport;

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CostAllocations]') AND [c].[name] = N'AllocationStatus');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [CostAllocations] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [CostAllocations] ALTER COLUMN [AllocationStatus] nvarchar(max) NULL;

DELETE FROM [__EFMigrationsHistory]
WHERE [MigrationId] = N'20251220105351_AddReportingModule';

COMMIT;
GO

