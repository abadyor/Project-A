using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnasSert.Accounting.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddReportingModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "AllocationStatus",
                table: "CostAllocations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "ReportDefinitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReportNameAR = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ReportNameEN = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ReportCategory = table.Column<int>(type: "int", nullable: false),
                    ReportType = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReportHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportDefinitionId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParametersJSON = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeneratedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportHistories_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportHistories_ReportDefinitions_ReportDefinitionId",
                        column: x => x.ReportDefinitionId,
                        principalTable: "ReportDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportParameters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportDefinitionId = table.Column<int>(type: "int", nullable: false),
                    ParameterName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ParameterType = table.Column<int>(type: "int", nullable: false),
                    ParameterLabelAR = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ParameterLabelEN = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    DefaultValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportParameters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportParameters_ReportDefinitions_ReportDefinitionId",
                        column: x => x.ReportDefinitionId,
                        principalTable: "ReportDefinitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReportDefinitions_ReportCode",
                table: "ReportDefinitions",
                column: "ReportCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReportHistories_CompanyId",
                table: "ReportHistories",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportHistories_ReportDefinitionId",
                table: "ReportHistories",
                column: "ReportDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportParameters_ReportDefinitionId",
                table: "ReportParameters",
                column: "ReportDefinitionId");

            // Initial Report Definitions
            migrationBuilder.Sql(@"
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
");

            // Initial Report Parameters
            migrationBuilder.Sql(@"
DECLARE @TB_ID INT = (SELECT [Id] FROM [ReportDefinitions] WHERE [ReportCode] = 'TB');
INSERT INTO [ReportParameters] ([ReportDefinitionId], [ParameterName], [ParameterType], [ParameterLabelAR], [IsRequired], [DefaultValue], [CreatedDate], [CreatedAt], [IsDeleted])
VALUES 
(@TB_ID, 'StartDate', 0, N'من تاريخ', 1, NULL, GETUTCDATE(), GETUTCDATE(), 0),
(@TB_ID, 'EndDate', 0, N'إلى تاريخ', 1, NULL, GETUTCDATE(), GETUTCDATE(), 0),
(@TB_ID, 'CompanyID', 3, N'الشركة', 1, NULL, GETUTCDATE(), GETUTCDATE(), 0);
");

            // Stored Procedures
            migrationBuilder.Sql(@"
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
END;");
            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_IncomeStatementReport
    @CompanyID INT, @StartDate DATE, @EndDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    WITH Revenue AS (
        SELECT N'إيرادات' AS Category, SUM(ed.CreditAmount - ed.DebitAmount) AS Amount
        FROM [EntryDetails] ed JOIN [ChartOfAccounts] a ON ed.AccountId = a.Id JOIN [GeneralJournals] gj ON ed.JournalId = gj.Id
        WHERE a.CompanyId = @CompanyID AND gj.JournalDate BETWEEN @StartDate AND @EndDate AND gj.Posted = 1 AND a.[Type] = 3 -- Revenue
    ),
    Expenses AS (
        SELECT N'مصاريف' AS Category, SUM(ed.DebitAmount - ed.CreditAmount) AS Amount
        FROM [EntryDetails] ed JOIN [ChartOfAccounts] a ON ed.AccountId = a.Id JOIN [GeneralJournals] gj ON ed.JournalId = gj.Id
        WHERE a.CompanyId = @CompanyID AND gj.JournalDate BETWEEN @StartDate AND @EndDate AND gj.Posted = 1 AND a.[Type] = 4 -- Expense
    )
    SELECT Category, Amount FROM Revenue
    UNION ALL SELECT Category, Amount FROM Expenses
    UNION ALL SELECT N'صافي الربح/الخسارة' AS Category, (SELECT ISNULL(Amount, 0) FROM Revenue) - (SELECT ISNULL(Amount, 0) FROM Expenses) AS Amount;
END;");

            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_BalanceSheetReport
    @CompanyID INT, @AsOfDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT N'الأصول' AS Section, a.AccountNameAR, SUM(ed.DebitAmount - ed.CreditAmount) AS Balance
    FROM [EntryDetails] ed JOIN [ChartOfAccounts] a ON ed.AccountId = a.Id JOIN [GeneralJournals] gj ON ed.JournalId = gj.Id
    WHERE a.CompanyId = @CompanyID AND gj.JournalDate <= @AsOfDate AND gj.Posted = 1 AND a.[Type] = 0 -- Asset
    GROUP BY a.AccountNameAR
    UNION ALL
    SELECT N'الخصوم' AS Section, a.AccountNameAR, SUM(ed.CreditAmount - ed.DebitAmount) AS Balance
    FROM [EntryDetails] ed JOIN [ChartOfAccounts] a ON ed.AccountId = a.Id JOIN [GeneralJournals] gj ON ed.JournalId = gj.Id
    WHERE a.CompanyId = @CompanyID AND gj.JournalDate <= @AsOfDate AND gj.Posted = 1 AND a.[Type] = 1 -- Liability
    GROUP BY a.AccountNameAR
    UNION ALL
    SELECT N'حقوق الملكية' AS Section, a.AccountNameAR, SUM(ed.CreditAmount - ed.DebitAmount) AS Balance
    FROM [EntryDetails] ed JOIN [ChartOfAccounts] a ON ed.AccountId = a.Id JOIN [GeneralJournals] gj ON ed.JournalId = gj.Id
    WHERE a.CompanyId = @CompanyID AND gj.JournalDate <= @AsOfDate AND gj.Posted = 1 AND a.[Type] = 2 -- Equity
    GROUP BY a.AccountNameAR;
END;");

            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_CustomerAccountReport
    @CustomerID INT, @StartDate DATE, @EndDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        gj.JournalDate AS TransactionDate, 
        gj.JournalNumber AS DocumentNumber, 
        gj.[Description], 
        ed.DebitAmount AS Debit, 
        ed.CreditAmount AS Credit,
        (SELECT SUM(ed2.DebitAmount - ed2.CreditAmount)
         FROM [EntryDetails] ed2 
         JOIN [GeneralJournals] gj2 ON ed2.JournalId = gj2.Id
         WHERE ed2.CustomerId = @CustomerID AND gj2.Posted = 1
         AND (gj2.JournalDate < gj.JournalDate OR (gj2.JournalDate = gj.JournalDate AND gj2.Id <= gj.Id))
        ) AS RunningBalance
    FROM [EntryDetails] ed JOIN [GeneralJournals] gj ON ed.JournalId = gj.Id
    WHERE ed.CustomerId = @CustomerID AND gj.JournalDate BETWEEN @StartDate AND @EndDate AND gj.Posted = 1
    ORDER BY gj.JournalDate, gj.Id;
END;");

            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_CustomerAgingReport
    @CompanyID INT, @AsOfDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    WITH CustomerBalances AS (
        SELECT c.Id AS CustomerId, c.CustomerName, c.CustomerCode, SUM(ed.DebitAmount - ed.CreditAmount) AS TotalBalance,
        SUM(CASE WHEN gj.JournalDate >= DATEADD(DAY, -30, @AsOfDate) THEN ed.DebitAmount - ed.CreditAmount ELSE 0 END) AS [Current],
        SUM(CASE WHEN gj.JournalDate BETWEEN DATEADD(DAY, -60, @AsOfDate) AND DATEADD(DAY, -31, @AsOfDate) THEN ed.DebitAmount - ed.CreditAmount ELSE 0 END) AS Days30,
        SUM(CASE WHEN gj.JournalDate BETWEEN DATEADD(DAY, -90, @AsOfDate) AND DATEADD(DAY, -61, @AsOfDate) THEN ed.DebitAmount - ed.CreditAmount ELSE 0 END) AS Days60,
        SUM(CASE WHEN gj.JournalDate < DATEADD(DAY, -90, @AsOfDate) THEN ed.DebitAmount - ed.CreditAmount ELSE 0 END) AS Over90
        FROM [Customers] c LEFT JOIN [EntryDetails] ed ON c.Id = ed.CustomerId LEFT JOIN [GeneralJournals] gj ON ed.JournalId = gj.Id
        WHERE c.CompanyId = @CompanyID AND gj.JournalDate <= @AsOfDate AND gj.Posted = 1
        GROUP BY c.Id, c.CustomerName, c.CustomerCode
    )
    SELECT cb.CustomerId, cb.CustomerName, cb.CustomerCode, cb.TotalBalance, cb.[Current], cb.Days30, cb.Days60, cb.Over90,
    CASE WHEN cb.TotalBalance > c.CreditLimit THEN N'تجاوز الحد الائتماني' WHEN cb.Over90 > 0 THEN N'متأخر أكثر من 90 يوم' ELSE N'جاري' END AS Status
    FROM CustomerBalances cb JOIN [Customers] c ON cb.CustomerId = c.Id WHERE cb.TotalBalance > 0;
END;");

            // Views
            migrationBuilder.Sql(@"
CREATE VIEW vw_QuickTrialBalance AS
SELECT c.CompanyName, a.AccountCode, a.AccountNameAR, a.[Type] AS AccountType, SUM(ed.DebitAmount) AS TotalDebit, SUM(ed.CreditAmount) AS TotalCredit,
CASE WHEN a.AccountNature = 0 THEN SUM(ed.DebitAmount - ed.CreditAmount) ELSE SUM(ed.CreditAmount - ed.DebitAmount) END AS Balance
FROM [Companies] c JOIN [ChartOfAccounts] a ON c.Id = a.CompanyId LEFT JOIN [EntryDetails] ed ON a.Id = ed.AccountId LEFT JOIN [GeneralJournals] gj ON ed.JournalId = gj.Id
WHERE gj.Posted = 1 GROUP BY c.Id, c.CompanyName, a.Id, a.AccountCode, a.AccountNameAR, a.[Type], a.AccountNature;");

            // Indexes
            migrationBuilder.Sql("CREATE INDEX IX_GJ_Company_Posted_Date ON [GeneralJournals](CompanyId, Posted, JournalDate);");
            migrationBuilder.Sql("CREATE INDEX IX_ED_Account_Project ON [EntryDetails](AccountId, ProjectId);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReportHistories");

            migrationBuilder.DropTable(
                name: "ReportParameters");

            migrationBuilder.DropTable(
                name: "ReportDefinitions");

            migrationBuilder.Sql("IF OBJECT_ID('sp_TrialBalanceReport', 'P') IS NOT NULL DROP PROCEDURE sp_TrialBalanceReport;");
            migrationBuilder.Sql("IF OBJECT_ID('sp_IncomeStatementReport', 'P') IS NOT NULL DROP PROCEDURE sp_IncomeStatementReport;");
            migrationBuilder.Sql("IF OBJECT_ID('sp_BalanceSheetReport', 'P') IS NOT NULL DROP PROCEDURE sp_BalanceSheetReport;");
            migrationBuilder.Sql("IF OBJECT_ID('sp_CustomerAccountReport', 'P') IS NOT NULL DROP PROCEDURE sp_CustomerAccountReport;");
            migrationBuilder.Sql("IF OBJECT_ID('sp_CustomerAgingReport', 'P') IS NOT NULL DROP PROCEDURE sp_CustomerAgingReport;");
            migrationBuilder.Sql("IF OBJECT_ID('vw_QuickTrialBalance', 'V') IS NOT NULL DROP VIEW vw_QuickTrialBalance;");
            migrationBuilder.Sql("IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_GJ_Company_Posted_Date' AND object_id = OBJECT_ID('GeneralJournals')) DROP INDEX IX_GJ_Company_Posted_Date ON [GeneralJournals];");
            migrationBuilder.Sql("IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ED_Account_Project' AND object_id = OBJECT_ID('EntryDetails')) DROP INDEX IX_ED_Account_Project ON [EntryDetails];");
            migrationBuilder.AlterColumn<string>(
                name: "AllocationStatus",
                table: "CostAllocations",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
