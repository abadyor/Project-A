using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class ReportDefinitionDto
    {
        public int Id { get; set; }
        public string ReportCode { get; set; } = string.Empty;
        public string ReportNameAR { get; set; } = string.Empty;
        public string? ReportNameEN { get; set; }
        public ReportCategory ReportCategory { get; set; }
        public ReportType ReportType { get; set; }
        public bool IsActive { get; set; }
        public List<ReportParameterDto> Parameters { get; set; } = new();
    }

    public class ReportParameterDto
    {
        public int Id { get; set; }
        public string ParameterName { get; set; } = string.Empty;
        public ParameterType ParameterType { get; set; }
        public string? ParameterLabelAR { get; set; }
        public string? ParameterLabelEN { get; set; }
        public bool IsRequired { get; set; }
        public string? DefaultValue { get; set; }
    }

    public class ReportHistoryDto
    {
        public int Id { get; set; }
        public int ReportDefinitionId { get; set; }
        public string ReportName { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? ParametersJSON { get; set; }
        public DateTime GeneratedDate { get; set; }
        public string? FilePath { get; set; }
    }

    public class ExecuteReportRequest
    {
        public string ReportCode { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public Dictionary<string, string> Parameters { get; set; } = new();
    }

    // --- Report Result DTOs ---

    public class TrialBalanceReportDto
    {
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public decimal OpeningBalance { get; set; }
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public decimal ClosingBalance { get; set; }
    }

    public class AgingReportDto
    {
        public int EntityId { get; set; } // Customer or Supplier Id
        public string EntityName { get; set; } = string.Empty;
        public decimal CurrentAmount { get; set; }
        public decimal Days30 { get; set; }
        public decimal Days60 { get; set; }
        public decimal Days90 { get; set; }
        public decimal Days90Plus { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class BudgetAnalysisReportDto
    {
        public string ItemName { get; set; } = string.Empty; // Project or Cost Center
        public decimal BudgetAmount { get; set; }
        public decimal ActualAmount { get; set; }
        public decimal VarianceAmount { get; set; }
        public double VariancePercentage { get; set; }
        public string Status { get; set; } = string.Empty; // Over/Under
    }

    // ============================================
    // Advanced Financial Reports DTOs (20 Reports)
    // ============================================

    // 1. Balance Sheet (قائمة المركز المالي)
    public class BalanceSheetDto
    {
        public DateTime AsOfDate { get; set; }
        public string CurrencyCode { get; set; } = "LYD";
        public List<BalanceSheetItemDto> Assets { get; set; } = new();
        public List<BalanceSheetItemDto> Liabilities { get; set; } = new();
        public List<BalanceSheetItemDto> Equity { get; set; } = new();
        public decimal TotalAssets { get; set; }
        public decimal TotalLiabilities { get; set; }
        public decimal TotalEquity { get; set; }
    }

    public class BalanceSheetItemDto
    {
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int Level { get; set; }
        public bool IsTotal { get; set; }
    }

    // 2. Income Statement (قائمة الدخل)
    public class IncomeStatementDto
    {
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public string CurrencyCode { get; set; } = "LYD";
        public List<IncomeStatementItemDto> Revenues { get; set; } = new();
        public List<IncomeStatementItemDto> Expenses { get; set; } = new();
        public decimal TotalRevenue { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal NetIncome { get; set; }
    }

    public class IncomeStatementItemDto
    {
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int Level { get; set; }
        public bool IsTotal { get; set; }
    }

    // 3. Cash Flow Statement (قائمة التدفقات النقدية)
    public class CashFlowStatementDto
    {
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public string CurrencyCode { get; set; } = "LYD";
        public decimal OperatingActivities { get; set; }
        public decimal InvestingActivities { get; set; }
        public decimal FinancingActivities { get; set; }
        public decimal NetCashFlow { get; set; }
        public decimal OpeningCashBalance { get; set; }
        public decimal ClosingCashBalance { get; set; }
        public List<CashFlowItemDto> OperatingItems { get; set; } = new();
        public List<CashFlowItemDto> InvestingItems { get; set; } = new();
        public List<CashFlowItemDto> FinancingItems { get; set; } = new();
    }

    public class CashFlowItemDto
    {
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Category { get; set; } = string.Empty;
    }

    // 4. Statement of Changes in Equity (قائمة التغيرات في حقوق الملكية)
    public class EquityChangesStatementDto
    {
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public decimal OpeningEquity { get; set; }
        public decimal NetIncome { get; set; }
        public decimal Dividends { get; set; }
        public decimal CapitalContributions { get; set; }
        public decimal OtherChanges { get; set; }
        public decimal ClosingEquity { get; set; }
        public List<EquityChangeItemDto> Changes { get; set; } = new();
    }

    public class EquityChangeItemDto
    {
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime ChangeDate { get; set; }
    }

    // 5. Comparative Balance Sheet (الميزانية المقارنة)
    public class ComparativeBalanceSheetDto
    {
        public DateTime CurrentDate { get; set; }
        public DateTime PreviousDate { get; set; }
        public string CurrencyCode { get; set; } = "LYD";
        public List<ComparativeBalanceSheetItemDto> Items { get; set; } = new();
    }

    public class ComparativeBalanceSheetItemDto
    {
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public decimal CurrentAmount { get; set; }
        public decimal PreviousAmount { get; set; }
        public decimal ChangeAmount { get; set; }
        public double ChangePercentage { get; set; }
        public string Category { get; set; } = string.Empty; // Asset, Liability, Equity
    }

    // 6. Comparative Income Statement (قائمة الدخل المقارنة)
    public class ComparativeIncomeStatementDto
    {
        public DateTime CurrentPeriodStart { get; set; }
        public DateTime CurrentPeriodEnd { get; set; }
        public DateTime PreviousPeriodStart { get; set; }
        public DateTime PreviousPeriodEnd { get; set; }
        public string CurrencyCode { get; set; } = "LYD";
        public List<ComparativeIncomeItemDto> Items { get; set; } = new();
        public decimal CurrentTotalRevenue { get; set; }
        public decimal PreviousTotalRevenue { get; set; }
        public decimal CurrentNetIncome { get; set; }
        public decimal PreviousNetIncome { get; set; }
    }

    public class ComparativeIncomeItemDto
    {
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public decimal CurrentAmount { get; set; }
        public decimal PreviousAmount { get; set; }
        public decimal ChangeAmount { get; set; }
        public double ChangePercentage { get; set; }
        public string Category { get; set; } = string.Empty; // Revenue, Expense
    }

    // 7. Cash Flow by Activity (التدفقات النقدية حسب الأنشطة)
    public class CashFlowByActivityDto
    {
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public List<ActivityCashFlowDto> Activities { get; set; } = new();
    }

    public class ActivityCashFlowDto
    {
        public string ActivityType { get; set; } = string.Empty; // Operating, Investing, Financing
        public string Description { get; set; } = string.Empty;
        public decimal Inflow { get; set; }
        public decimal Outflow { get; set; }
        public decimal NetFlow { get; set; }
    }

    // 8. Profitability Analysis (تحليل الربحية)
    public class ProfitabilityAnalysisDto
    {
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public decimal Revenue { get; set; }
        public decimal CostOfGoodsSold { get; set; }
        public decimal GrossProfit { get; set; }
        public double GrossProfitMargin { get; set; }
        public decimal OperatingExpenses { get; set; }
        public decimal OperatingIncome { get; set; }
        public double OperatingMargin { get; set; }
        public decimal NetIncome { get; set; }
        public double NetProfitMargin { get; set; }
        public decimal ReturnOnAssets { get; set; }
        public decimal ReturnOnEquity { get; set; }
    }

    // 9. Liquidity Analysis (تحليل السيولة)
    public class LiquidityAnalysisDto
    {
        public DateTime AsOfDate { get; set; }
        public decimal CurrentAssets { get; set; }
        public decimal CurrentLiabilities { get; set; }
        public decimal QuickAssets { get; set; }
        public decimal CashAndEquivalents { get; set; }
        public double CurrentRatio { get; set; }
        public double QuickRatio { get; set; }
        public double CashRatio { get; set; }
        public decimal WorkingCapital { get; set; }
    }

    // 10. Solvency Analysis (تحليل الملاءة المالية)
    public class SolvencyAnalysisDto
    {
        public DateTime AsOfDate { get; set; }
        public decimal TotalAssets { get; set; }
        public decimal TotalLiabilities { get; set; }
        public decimal TotalEquity { get; set; }
        public decimal LongTermDebt { get; set; }
        public double DebtToEquityRatio { get; set; }
        public double DebtToAssetsRatio { get; set; }
        public double EquityRatio { get; set; }
        public double TimesInterestEarned { get; set; }
    }

    // 11. Consolidated Balance Sheet (الميزانية المجمعة)
    // Note: ConsolidatedBalanceSheetDto and ConsolidatedIncomeStatementDto are defined in ConsolidationDtos.cs
    // Using helper DTOs for report-specific formatting
    
    public class ConsolidatedBalanceSheetItemDto
    {
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public decimal ConsolidatedAmount { get; set; }
        public string Category { get; set; } = string.Empty;
        public List<CompanyAmountDto> CompanyAmounts { get; set; } = new();
    }

    public class CompanyAmountDto
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string CurrencyCode { get; set; } = string.Empty;
    }

    public class CompanyBreakdownDto
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public decimal Assets { get; set; }
        public decimal Liabilities { get; set; }
        public decimal Equity { get; set; }
    }

    // 12. Consolidated Income Statement (قائمة الدخل المجمعة)
    // Note: ConsolidatedIncomeStatementDto is defined in ConsolidationDtos.cs
    
    public class ConsolidatedIncomeItemDto
    {
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public decimal ConsolidatedAmount { get; set; }
        public string Category { get; set; } = string.Empty; // Revenue, Expense
        public List<CompanyAmountDto> CompanyAmounts { get; set; } = new();
    }

    // 13. Accounts Receivable Aging (تعمير الذمم المدينة - محسّن)
    public class AccountsReceivableAgingDto
    {
        public DateTime AsOfDate { get; set; }
        public List<ReceivableAgingItemDto> Items { get; set; } = new();
        public decimal TotalCurrent { get; set; }
        public decimal TotalDays30 { get; set; }
        public decimal TotalDays60 { get; set; }
        public decimal TotalDays90 { get; set; }
        public decimal TotalDays90Plus { get; set; }
        public decimal GrandTotal { get; set; }
    }

    public class ReceivableAgingItemDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal InvoiceAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceAmount { get; set; }
        public int DaysPastDue { get; set; }
        public decimal CurrentAmount { get; set; }
        public decimal Days30Amount { get; set; }
        public decimal Days60Amount { get; set; }
        public decimal Days90Amount { get; set; }
        public decimal Days90PlusAmount { get; set; }
    }

    // 14. Accounts Payable Aging (تعمير الذمم الدائنة)
    public class AccountsPayableAgingDto
    {
        public DateTime AsOfDate { get; set; }
        public List<PayableAgingItemDto> Items { get; set; } = new();
        public decimal TotalCurrent { get; set; }
        public decimal TotalDays30 { get; set; }
        public decimal TotalDays60 { get; set; }
        public decimal TotalDays90 { get; set; }
        public decimal TotalDays90Plus { get; set; }
        public decimal GrandTotal { get; set; }
    }

    public class PayableAgingItemDto
    {
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal InvoiceAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceAmount { get; set; }
        public int DaysPastDue { get; set; }
        public decimal CurrentAmount { get; set; }
        public decimal Days30Amount { get; set; }
        public decimal Days60Amount { get; set; }
        public decimal Days90Amount { get; set; }
        public decimal Days90PlusAmount { get; set; }
    }

    // 15. Inventory Valuation Report (تقييم المخزون)
    public class InventoryValuationDto
    {
        public DateTime AsOfDate { get; set; }
        public string ValuationMethod { get; set; } = string.Empty; // FIFO, LIFO, Average
        public List<InventoryValuationItemDto> Items { get; set; } = new();
        public decimal TotalQuantity { get; set; }
        public decimal TotalCost { get; set; }
        public decimal TotalValue { get; set; }
    }

    public class InventoryValuationItemDto
    {
        public int ItemId { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalCost { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalValue { get; set; }
        public string Location { get; set; } = string.Empty;
    }

    // 16. Fixed Assets Register (سجل الأصول الثابتة)
    public class FixedAssetsRegisterDto
    {
        public DateTime AsOfDate { get; set; }
        public List<FixedAssetItemDto> Assets { get; set; } = new();
        public decimal TotalPurchaseCost { get; set; }
        public decimal TotalAccumulatedDepreciation { get; set; }
        public decimal TotalBookValue { get; set; }
    }

    public class FixedAssetItemDto
    {
        public int AssetId { get; set; }
        public string AssetCode { get; set; } = string.Empty;
        public string AssetName { get; set; } = string.Empty;
        public string AssetType { get; set; } = string.Empty;
        public DateTime PurchaseDate { get; set; }
        public decimal PurchaseCost { get; set; }
        public decimal AccumulatedDepreciation { get; set; }
        public decimal BookValue { get; set; }
        public int UsefulLife { get; set; }
        public string DepreciationMethod { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string CostCenter { get; set; } = string.Empty;
    }

    // 17. Depreciation Schedule (جدول الإهلاك)
    public class DepreciationScheduleDto
    {
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public List<DepreciationScheduleItemDto> Items { get; set; } = new();
        public decimal TotalDepreciation { get; set; }
    }

    public class DepreciationScheduleItemDto
    {
        public int AssetId { get; set; }
        public string AssetCode { get; set; } = string.Empty;
        public string AssetName { get; set; } = string.Empty;
        public DateTime DepreciationDate { get; set; }
        public decimal DepreciationAmount { get; set; }
        public decimal AccumulatedDepreciation { get; set; }
        public decimal BookValue { get; set; }
        public string JournalNumber { get; set; } = string.Empty;
    }

    // 18. Tax Report (تقرير الضريبي)
    public class TaxReportDto
    {
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public string TaxType { get; set; } = string.Empty; // VAT, Income Tax, etc.
        public List<TaxReportItemDto> Items { get; set; } = new();
        public decimal TotalTaxableAmount { get; set; }
        public decimal TotalTaxAmount { get; set; }
        public decimal TotalPaidAmount { get; set; }
        public decimal TotalDueAmount { get; set; }
    }

    public class TaxReportItemDto
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public string EntityName { get; set; } = string.Empty; // Customer or Supplier
        public decimal TaxableAmount { get; set; }
        public decimal TaxRate { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DueAmount { get; set; }
        public string TaxType { get; set; } = string.Empty;
    }

    // 19. General Ledger (دفتر الأستاذ العام)
    public class GeneralLedgerDto
    {
        public int AccountId { get; set; }
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public decimal OpeningBalance { get; set; }
        public List<GeneralLedgerEntryDto> Entries { get; set; } = new();
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public decimal ClosingBalance { get; set; }
    }

    public class GeneralLedgerEntryDto
    {
        public DateTime EntryDate { get; set; }
        public string JournalNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ReferenceNumber { get; set; } = string.Empty;
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public decimal RunningBalance { get; set; }
    }

    // 20. Journal Entries Report (تقرير القيود اليومية)
    public class JournalEntriesReportDto
    {
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public List<JournalEntryReportItemDto> Entries { get; set; } = new();
        public int TotalEntries { get; set; }
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
    }

    public class JournalEntryReportItemDto
    {
        public int JournalId { get; set; }
        public string JournalNumber { get; set; } = string.Empty;
        public DateTime JournalDate { get; set; }
        public string JournalType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ReferenceNumber { get; set; } = string.Empty;
        public bool Posted { get; set; }
        public DateTime? PostedDate { get; set; }
        public List<JournalEntryDetailDto> Details { get; set; } = new();
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
    }

    public class JournalEntryDetailDto
    {
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
    }
}
