using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.Data.SqlClient;

namespace AnasSert.Accounting.Application.Services
{
    public class ReportService : IReportService
    {
        private readonly IAsyncRepository<GeneralJournal> _journalRepository;
        private readonly IAsyncRepository<CustomerInvoice> _invoiceRepository;
        private readonly IAsyncRepository<SupplierInvoice> _supplierInvoiceRepository;
        private readonly IAsyncRepository<ProjectBudget> _budgetRepository;
        private readonly IAsyncRepository<ChartOfAccount> _accountRepository;
        private readonly IAsyncRepository<Customer> _customerRepository;
        private readonly IAsyncRepository<Supplier> _supplierRepository;
        private readonly IAsyncRepository<EntryDetail> _entryDetailRepository;
        private readonly IAsyncRepository<FixedAsset> _fixedAssetRepository;
        private readonly IAsyncRepository<AssetDepreciation> _depreciationRepository;
        private readonly IAsyncRepository<InventoryItem> _inventoryRepository;
        private readonly IAsyncRepository<BankAccount> _bankAccountRepository;
        private readonly IAsyncRepository<TaxRate> _taxRateRepository;
        private readonly IAsyncRepository<InvoiceTax> _invoiceTaxRepository;
        private readonly IConsolidationService _consolidationService;
        private readonly IDbExecutor _dbExecutor;

        public ReportService(
            IAsyncRepository<GeneralJournal> journalRepository,
            IAsyncRepository<CustomerInvoice> invoiceRepository,
            IAsyncRepository<SupplierInvoice> supplierInvoiceRepository,
            IAsyncRepository<ProjectBudget> budgetRepository,
            IAsyncRepository<ChartOfAccount> accountRepository,
            IAsyncRepository<Customer> customerRepository,
            IAsyncRepository<Supplier> supplierRepository,
            IAsyncRepository<EntryDetail> entryDetailRepository,
            IAsyncRepository<FixedAsset> fixedAssetRepository,
            IAsyncRepository<AssetDepreciation> depreciationRepository,
            IAsyncRepository<InventoryItem> inventoryRepository,
            IAsyncRepository<BankAccount> bankAccountRepository,
            IAsyncRepository<TaxRate> taxRateRepository,
            IAsyncRepository<InvoiceTax> invoiceTaxRepository,
            IConsolidationService consolidationService,
            IDbExecutor dbExecutor)
        {
            _journalRepository = journalRepository;
            _invoiceRepository = invoiceRepository;
            _supplierInvoiceRepository = supplierInvoiceRepository;
            _budgetRepository = budgetRepository;
            _accountRepository = accountRepository;
            _customerRepository = customerRepository;
            _supplierRepository = supplierRepository;
            _entryDetailRepository = entryDetailRepository;
            _fixedAssetRepository = fixedAssetRepository;
            _depreciationRepository = depreciationRepository;
            _inventoryRepository = inventoryRepository;
            _bankAccountRepository = bankAccountRepository;
            _taxRateRepository = taxRateRepository;
            _invoiceTaxRepository = invoiceTaxRepository;
            _consolidationService = consolidationService;
            _dbExecutor = dbExecutor;
        }

        public async Task<IReadOnlyList<ReportDefinitionDto>> GetAvailableReportsAsync()
        {
            // Complete list of 20+ advanced accounting reports
            return await Task.FromResult(new List<ReportDefinitionDto>
            {
                // Basic Reports
                new ReportDefinitionDto { ReportCode = "TRIAL_BALANCE", ReportNameAR = "ميزان المراجعة", ReportNameEN = "Trial Balance", ReportCategory = ReportCategory.Financial },
                new ReportDefinitionDto { ReportCode = "AGING_RECEIVABLE", ReportNameAR = "تعمير الذمم المدينة", ReportNameEN = "Aging Receivables", ReportCategory = ReportCategory.Customers },
                new ReportDefinitionDto { ReportCode = "BUDGET_VARIANCE", ReportNameAR = "تحليل انحراف الموازنة", ReportNameEN = "Budget Variance Analysis", ReportCategory = ReportCategory.Financial },
                
                // Financial Statements (1-4)
                new ReportDefinitionDto { ReportCode = "BALANCE_SHEET", ReportNameAR = "قائمة المركز المالي", ReportNameEN = "Balance Sheet", ReportCategory = ReportCategory.Financial },
                new ReportDefinitionDto { ReportCode = "INCOME_STATEMENT", ReportNameAR = "قائمة الدخل", ReportNameEN = "Income Statement", ReportCategory = ReportCategory.Financial },
                new ReportDefinitionDto { ReportCode = "CASH_FLOW_STATEMENT", ReportNameAR = "قائمة التدفقات النقدية", ReportNameEN = "Cash Flow Statement", ReportCategory = ReportCategory.Financial },
                new ReportDefinitionDto { ReportCode = "EQUITY_CHANGES", ReportNameAR = "قائمة التغيرات في حقوق الملكية", ReportNameEN = "Statement of Changes in Equity", ReportCategory = ReportCategory.Financial },
                
                // Comparative Reports (5-6)
                new ReportDefinitionDto { ReportCode = "COMPARATIVE_BALANCE_SHEET", ReportNameAR = "الميزانية المقارنة", ReportNameEN = "Comparative Balance Sheet", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Comparison },
                new ReportDefinitionDto { ReportCode = "COMPARATIVE_INCOME_STATEMENT", ReportNameAR = "قائمة الدخل المقارنة", ReportNameEN = "Comparative Income Statement", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Comparison },
                
                // Analysis Reports (7-10)
                new ReportDefinitionDto { ReportCode = "CASH_FLOW_BY_ACTIVITY", ReportNameAR = "التدفقات النقدية حسب الأنشطة", ReportNameEN = "Cash Flow by Activity", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "PROFITABILITY_ANALYSIS", ReportNameAR = "تحليل الربحية", ReportNameEN = "Profitability Analysis", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "LIQUIDITY_ANALYSIS", ReportNameAR = "تحليل السيولة", ReportNameEN = "Liquidity Analysis", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "SOLVENCY_ANALYSIS", ReportNameAR = "تحليل الملاءة المالية", ReportNameEN = "Solvency Analysis", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Analysis },
                
                // Consolidated Reports (11-12)
                new ReportDefinitionDto { ReportCode = "CONSOLIDATED_BALANCE_SHEET", ReportNameAR = "الميزانية المجمعة", ReportNameEN = "Consolidated Balance Sheet", ReportCategory = ReportCategory.Financial },
                new ReportDefinitionDto { ReportCode = "CONSOLIDATED_INCOME_STATEMENT", ReportNameAR = "قائمة الدخل المجمعة", ReportNameEN = "Consolidated Income Statement", ReportCategory = ReportCategory.Financial },
                
                // Receivables & Payables (13-14)
                new ReportDefinitionDto { ReportCode = "ACCOUNTS_RECEIVABLE_AGING", ReportNameAR = "تعمير الذمم المدينة (مفصل)", ReportNameEN = "Accounts Receivable Aging (Detailed)", ReportCategory = ReportCategory.Customers },
                new ReportDefinitionDto { ReportCode = "ACCOUNTS_PAYABLE_AGING", ReportNameAR = "تعمير الذمم الدائنة", ReportNameEN = "Accounts Payable Aging", ReportCategory = ReportCategory.Suppliers },
                
                // Inventory & Assets (15-17)
                new ReportDefinitionDto { ReportCode = "INVENTORY_VALUATION", ReportNameAR = "تقييم المخزون", ReportNameEN = "Inventory Valuation Report", ReportCategory = ReportCategory.Inventory },
                new ReportDefinitionDto { ReportCode = "FIXED_ASSETS_REGISTER", ReportNameAR = "سجل الأصول الثابتة", ReportNameEN = "Fixed Assets Register", ReportCategory = ReportCategory.Assets },
                new ReportDefinitionDto { ReportCode = "DEPRECIATION_SCHEDULE", ReportNameAR = "جدول الإهلاك", ReportNameEN = "Depreciation Schedule", ReportCategory = ReportCategory.Assets },
                
                // Tax & Ledger (18-20)
                new ReportDefinitionDto { ReportCode = "TAX_REPORT", ReportNameAR = "تقرير الضريبي", ReportNameEN = "Tax Report", ReportCategory = ReportCategory.Tax },
                new ReportDefinitionDto { ReportCode = "GENERAL_LEDGER", ReportNameAR = "دفتر الأستاذ العام", ReportNameEN = "General Ledger", ReportCategory = ReportCategory.Financial },
                new ReportDefinitionDto { ReportCode = "JOURNAL_ENTRIES_REPORT", ReportNameAR = "تقرير القيود اليومية", ReportNameEN = "Journal Entries Report", ReportCategory = ReportCategory.Financial },
                
                // Additional Advanced Reports
                new ReportDefinitionDto { ReportCode = "SALES_MONTHLY", ReportNameAR = "تقرير المبيعات الشهرية", ReportNameEN = "Monthly Sales Report", ReportCategory = ReportCategory.Financial },
                new ReportDefinitionDto { ReportCode = "OPERATING_EXPENSES", ReportNameAR = "تقرير المصروفات التشغيلية", ReportNameEN = "Operating Expenses Report", ReportCategory = ReportCategory.Financial },
                new ReportDefinitionDto { ReportCode = "KPI_REPORT", ReportNameAR = "مؤشرات الأداء الرئيسية", ReportNameEN = "KPI Report", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "REVENUE_BY_PROJECT", ReportNameAR = "الإيرادات حسب المشروع", ReportNameEN = "Revenue by Project", ReportCategory = ReportCategory.Projects },
                new ReportDefinitionDto { ReportCode = "SLOW_INVENTORY", ReportNameAR = "تقرير المخزون الراكد", ReportNameEN = "Slow Moving Inventory", ReportCategory = ReportCategory.Inventory },

                // New Advanced Reports (21-40)
                new ReportDefinitionDto { ReportCode = "CUSTOMER_PROFITABILITY", ReportNameAR = "ربحية العملاء", ReportNameEN = "Customer Profitability Analysis", ReportCategory = ReportCategory.Customers, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "SUPPLIER_PERFORMANCE", ReportNameAR = "أداء الموردين", ReportNameEN = "Supplier Performance Report", ReportCategory = ReportCategory.Suppliers, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "PROJECT_COST_ANALYSIS", ReportNameAR = "تحليل تكاليف المشاريع", ReportNameEN = "Project Cost Analysis", ReportCategory = ReportCategory.Projects, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "EMPLOYEE_COST_REPORT", ReportNameAR = "تقرير تكاليف الموظفين", ReportNameEN = "Employee Cost Report", ReportCategory = ReportCategory.HR, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "BANK_RECONCILIATION_SUMMARY", ReportNameAR = "ملخص التوفيق البنكي", ReportNameEN = "Bank Reconciliation Summary", ReportCategory = ReportCategory.Banking, ReportType = ReportType.Financial },

                new ReportDefinitionDto { ReportCode = "CASH_POSITION_REPORT", ReportNameAR = "تقرير المركز النقدي", ReportNameEN = "Cash Position Report", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "WORKING_CAPITAL_ANALYSIS", ReportNameAR = "تحليل رأس المال العامل", ReportNameEN = "Working Capital Analysis", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "RETURN_ON_ASSETS", ReportNameAR = "العائد على الأصول", ReportNameEN = "Return on Assets (ROA)", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "RETURN_ON_EQUITY", ReportNameAR = "العائد على حقوق الملكية", ReportNameEN = "Return on Equity (ROE)", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "DEBT_TO_EQUITY_RATIO", ReportNameAR = "نسبة الدين إلى حقوق الملكية", ReportNameEN = "Debt to Equity Ratio", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Analysis },

                new ReportDefinitionDto { ReportCode = "GROSS_MARGIN_ANALYSIS", ReportNameAR = "تحليل هامش الربح الإجمالي", ReportNameEN = "Gross Margin Analysis", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "OPERATING_MARGIN_ANALYSIS", ReportNameAR = "تحليل هامش الربح التشغيلي", ReportNameEN = "Operating Margin Analysis", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "NET_PROFIT_MARGIN", ReportNameAR = "هامش صافي الربح", ReportNameEN = "Net Profit Margin", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "ASSET_TURNOVER_RATIO", ReportNameAR = "معدل دوران الأصول", ReportNameEN = "Asset Turnover Ratio", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "INVENTORY_TURNOVER_RATIO", ReportNameAR = "معدل دوران المخزون", ReportNameEN = "Inventory Turnover Ratio", ReportCategory = ReportCategory.Inventory, ReportType = ReportType.Analysis },

                new ReportDefinitionDto { ReportCode = "ACCOUNTS_RECEIVABLE_TURNOVER", ReportNameAR = "معدل دوران الذمم المدينة", ReportNameEN = "Accounts Receivable Turnover", ReportCategory = ReportCategory.Customers, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "ACCOUNTS_PAYABLE_TURNOVER", ReportNameAR = "معدل دوران الذمم الدائنة", ReportNameEN = "Accounts Payable Turnover", ReportCategory = ReportCategory.Suppliers, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "CASH_CONVERSION_CYCLE", ReportNameAR = "دورة تحويل النقد", ReportNameEN = "Cash Conversion Cycle", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "CUSTOMER_ACQUISITION_COST", ReportNameAR = "تكلفة اكتساب العميل", ReportNameEN = "Customer Acquisition Cost", ReportCategory = ReportCategory.Customers, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "CUSTOMER_LIFETIME_VALUE", ReportNameAR = "قيمة عمر العميل", ReportNameEN = "Customer Lifetime Value", ReportCategory = ReportCategory.Customers, ReportType = ReportType.Analysis },

                new ReportDefinitionDto { ReportCode = "PAYROLL_COST_ANALYSIS", ReportNameAR = "تحليل تكاليف الرواتب", ReportNameEN = "Payroll Cost Analysis", ReportCategory = ReportCategory.HR, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "EMPLOYEE_PRODUCTIVITY_REPORT", ReportNameAR = "تقرير إنتاجية الموظفين", ReportNameEN = "Employee Productivity Report", ReportCategory = ReportCategory.HR, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "ATTENDANCE_ANALYSIS", ReportNameAR = "تحليل الحضور والانصراف", ReportNameEN = "Attendance Analysis", ReportCategory = ReportCategory.HR, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "PROJECT_PROFITABILITY_MATRIX", ReportNameAR = "مصفوفة ربحية المشاريع", ReportNameEN = "Project Profitability Matrix", ReportCategory = ReportCategory.Projects, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "RISK_ASSESSMENT_REPORT", ReportNameAR = "تقرير تقييم المخاطر", ReportNameEN = "Risk Assessment Report", ReportCategory = ReportCategory.Financial, ReportType = ReportType.Analysis },
                new ReportDefinitionDto { ReportCode = "INVENTORY_MOVEMENT", ReportNameEN = "Inventory Movement Report", ReportNameAR = "تقرير حركة المخزون", ReportCategory = ReportCategory.Inventory },
                new ReportDefinitionDto { ReportCode = "PURCHASE_SUPPLIER", ReportNameEN = "Purchases by Supplier", ReportNameAR = "المشتريات حسب المورد", ReportCategory = ReportCategory.Suppliers },
                new ReportDefinitionDto { ReportCode = "EXPENSE_ANALYSIS", ReportNameEN = "Expense Analysis", ReportNameAR = "تحليل المصروفات", ReportCategory = ReportCategory.Financial },
                new ReportDefinitionDto { ReportCode = "SLOW_MOVING_INV", ReportNameEN = "Slow Moving Inventory", ReportNameAR = "المخزون راكد الحركة", ReportCategory = ReportCategory.Inventory },
                new ReportDefinitionDto { ReportCode = "CUSTOMER_STATEMENT", ReportNameEN = "Customer Statement", ReportNameAR = "كشف حساب عميل", ReportCategory = ReportCategory.Customers },
                new ReportDefinitionDto { ReportCode = "SUPPLIER_STATEMENT", ReportNameEN = "Supplier Statement", ReportNameAR = "كشف حساب مورد", ReportCategory = ReportCategory.Suppliers },
                new ReportDefinitionDto { ReportCode = "DAILY_SALES", ReportNameEN = "Daily Sales", ReportNameAR = "المب يعات اليومية", ReportCategory = ReportCategory.Customers }, // Assuming Sales maps to Customers category
                new ReportDefinitionDto { ReportCode = "TOP_ITEMS", ReportNameEN = "Top Selling Items", ReportNameAR = "الأصناف الأكثر مبيعاً", ReportCategory = ReportCategory.Inventory }, // Assuming Top Selling Items maps to Inventory category
                new ReportDefinitionDto { ReportCode = "SALES_BY_CUSTOMER", ReportNameAR = "المبيعات حسب العميل", ReportNameEN = "Sales By Customer", ReportCategory = ReportCategory.Customers }
            });
        }

        public async Task<ReportDefinitionDto?> GetReportDefinitionAsync(string reportCode)
        {
            var reports = await GetAvailableReportsAsync();
            return reports.FirstOrDefault(r => r.ReportCode == reportCode);
        }

        public async Task<dynamic> ExecuteReportAsync(ExecuteReportRequest request)
        {
            dynamic result; // Declare result variable here
            switch (request.ReportCode)
            {
                // Basic Reports
                case "TRIAL_BALANCE":
                    return await GenerateTrialBalance(request);
                case "AGING_RECEIVABLE":
                    return await GenerateAgingReceivable(request);
                case "BUDGET_VARIANCE":
                    return await GenerateBudgetVariance(request);

                // Financial Statements (1-4)
                case "BALANCE_SHEET":
                    return await GenerateBalanceSheet(request);
                case "INCOME_STATEMENT":
                    return await GenerateIncomeStatementDto(request);
                case "CASH_FLOW_STATEMENT":
                    return await GenerateCashFlowStatement(request);
                case "EQUITY_CHANGES":
                    return await GenerateEquityChangesStatement(request);

                // Comparative Reports (5-6)
                case "COMPARATIVE_BALANCE_SHEET":
                    result = await ExecuteStoredProcedure<ComparativeBalanceSheetItemDto>("sp_ComparativeBalanceSheet",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@CurrentDate", DateTime.Parse(request.Parameters["currentDate"])),
                        new SqlParameter("@PreviousDate", DateTime.Parse(request.Parameters["previousDate"])));
                    break;
                case "COMPARATIVE_INCOME_STATEMENT":
                    result = await ExecuteStoredProcedure<ComparativeIncomeItemDto>("sp_ComparativeIncomeStatement",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@CurrentStartDate", DateTime.Parse(request.Parameters["currentStartDate"])),
                        new SqlParameter("@CurrentEndDate", DateTime.Parse(request.Parameters["currentEndDate"])),
                        new SqlParameter("@PreviousStartDate", DateTime.Parse(request.Parameters["previousStartDate"])),
                        new SqlParameter("@PreviousEndDate", DateTime.Parse(request.Parameters["previousEndDate"])));
                    break;

                // Analysis Reports (7-10)
                case "CASH_FLOW_BY_ACTIVITY":
                    result = await ExecuteStoredProcedure<ActivityCashFlowDto>("sp_CashFlowByActivity",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "PROFITABILITY_ANALYSIS":
                    result = await ExecuteStoredProcedure<ProfitabilityAnalysisDto>("sp_ProfitabilityAnalysis",
                        new SqlParameter("@CompanyID", request.CompanyId),
                         new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "LIQUIDITY_ANALYSIS":
                    result = await ExecuteStoredProcedure<LiquidityAnalysisDto>("sp_LiquidityAnalysis",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@AsOfDate", DateTime.Parse(request.Parameters.ContainsKey("asOfDate") ? request.Parameters["asOfDate"] : DateTime.Now.ToString())));
                    break;
                case "SOLVENCY_ANALYSIS":
                    result = await ExecuteStoredProcedure<SolvencyAnalysisDto>("sp_SolvencyAnalysis",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@AsOfDate", DateTime.Parse(request.Parameters.ContainsKey("asOfDate") ? request.Parameters["asOfDate"] : DateTime.Now.ToString())));
                    break;

                // Consolidated Reports (11-12)
                case "CONSOLIDATED_BALANCE_SHEET":
                    // Basic Stub Call - Real consolidated needs ID
                    result = await ExecuteStoredProcedure<ConsolidatedBalanceSheetItemDto>("sp_ConsolidatedBalanceSheet",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@ConsolidationRunID", request.Parameters.ContainsKey("consolidationRunId") ? int.Parse(request.Parameters["consolidationRunId"]) : 0));
                    break;
                case "CONSOLIDATED_INCOME_STATEMENT":
                    result = await ExecuteStoredProcedure<ConsolidatedIncomeItemDto>("sp_ConsolidatedIncomeStatement",
                        new SqlParameter("@CompanyID", request.CompanyId),
                         new SqlParameter("@ConsolidationRunID", request.Parameters.ContainsKey("consolidationRunId") ? int.Parse(request.Parameters["consolidationRunId"]) : 0));
                    break;

                // Receivables & Payables (13-14)
                case "ACCOUNTS_RECEIVABLE_AGING":
                    return await GenerateAccountsReceivableAging(request);
                case "ACCOUNTS_PAYABLE_AGING":
                    return await GenerateAccountsPayableAging(request);

                // Inventory & Assets (15-17)
                case "INVENTORY_VALUATION":
                    return await GenerateInventoryValuation(request);
                case "FIXED_ASSETS_REGISTER":
                    return await GenerateFixedAssetsRegister(request);
                case "DEPRECIATION_SCHEDULE":
                    return await GenerateDepreciationSchedule(request);

                // Tax & Ledger (18-20)
                case "TAX_REPORT":
                    return await GenerateTaxReport(request);
                case "GENERAL_LEDGER":
                    return await GenerateGeneralLedger(request);
                case "JOURNAL_ENTRIES_REPORT":
                    return await GenerateJournalEntriesReport(request);

                // Additional Advanced Reports
                case "SALES_MONTHLY":
                    return await GetSalesMonthlyReportAsync(request.CompanyId,
                        int.Parse(request.Parameters["year"]),
                        request.Parameters.TryGetValue("month", out var month) ? int.Parse(month) : null);
                case "OPERATING_EXPENSES":
                    return await GetOperatingExpensesReportAsync(request.CompanyId,
                        DateTime.Parse(request.Parameters["startDate"]),
                        DateTime.Parse(request.Parameters["endDate"]));
                case "KPI_REPORT":
                    return await GetKPIReportAsync(request.CompanyId,
                        DateTime.Parse(request.Parameters["startDate"]),
                        DateTime.Parse(request.Parameters["endDate"]));
                case "REVENUE_BY_PROJECT":
                    return await GetRevenueByProjectReportAsync(request.CompanyId,
                        DateTime.Parse(request.Parameters["startDate"]),
                        DateTime.Parse(request.Parameters["endDate"]));
                case "SLOW_INVENTORY":
                    return await GetSlowMovingInventoryReportAsync(request.CompanyId,
                        request.Parameters.ContainsKey("daysThreshold") ? int.Parse(request.Parameters["daysThreshold"]) : 90);

                // New Advanced Reports (21-40)
                case "CUSTOMER_PROFITABILITY":
                    return await GenerateCustomerProfitabilityReport(request);
                case "SUPPLIER_PERFORMANCE":
                    result = await ExecuteStoredProcedure<SupplierPerformanceReportDto>("sp_SupplierPerformance",
                         new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "PROJECT_COST_ANALYSIS":
                    result = await ExecuteStoredProcedure<ProjectCostAnalysisReportDto>("sp_ProjectCostAnalysis",
                         new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "EMPLOYEE_COST_REPORT":
                    result = await ExecuteStoredProcedure<EmployeeCostReportDto>("sp_EmployeeCostReport",
                         new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "BANK_RECONCILIATION_SUMMARY":
                    result = await ExecuteStoredProcedure<BankReconciliationSummaryDto>("sp_BankReconciliationSummary",
                         new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;

                case "CASH_POSITION_REPORT":
                    result = await ExecuteStoredProcedure<CashPositionReportDto>("sp_CashPositionReport",
                         new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "WORKING_CAPITAL_ANALYSIS":
                    result = await ExecuteStoredProcedure<WorkingCapitalAnalysisDto>("sp_WorkingCapitalAnalysis",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "RETURN_ON_ASSETS":
                    result = await ExecuteStoredProcedure<RatioAnalysisDto>("sp_ReturnOnAssets",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "RETURN_ON_EQUITY":
                    result = await ExecuteStoredProcedure<RatioAnalysisDto>("sp_ReturnOnEquity",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "DEBT_TO_EQUITY_RATIO":
                    result = await ExecuteStoredProcedure<RatioAnalysisDto>("sp_DebtToEquityRatio",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;

                case "GROSS_MARGIN_ANALYSIS":
                    result = await ExecuteStoredProcedure<RatioAnalysisDto>("sp_GrossMarginAnalysis",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "OPERATING_MARGIN_ANALYSIS":
                    result = await ExecuteStoredProcedure<RatioAnalysisDto>("sp_OperatingMarginAnalysis",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "NET_PROFIT_MARGIN":
                    result = await ExecuteStoredProcedure<RatioAnalysisDto>("sp_NetProfitMargin",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "ASSET_TURNOVER_RATIO":
                    result = await ExecuteStoredProcedure<RatioAnalysisDto>("sp_AssetTurnoverRatio",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "INVENTORY_TURNOVER_RATIO":
                    result = await ExecuteStoredProcedure<RatioAnalysisDto>("sp_InventoryTurnoverRatio",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;

                case "ACCOUNTS_RECEIVABLE_TURNOVER":
                    result = await ExecuteStoredProcedure<RatioAnalysisDto>("sp_AccountsReceivableTurnover",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "ACCOUNTS_PAYABLE_TURNOVER":
                    result = await ExecuteStoredProcedure<RatioAnalysisDto>("sp_AccountsPayableTurnover",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "CASH_CONVERSION_CYCLE":
                    result = await ExecuteStoredProcedure<RatioAnalysisDto>("sp_CashConversionCycle",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "CUSTOMER_ACQUISITION_COST":
                    result = await ExecuteStoredProcedure<RatioAnalysisDto>("sp_CustomerAcquisitionCost",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "CUSTOMER_LIFETIME_VALUE":
                    result = await ExecuteStoredProcedure<RatioAnalysisDto>("sp_CustomerLifetimeValue",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;

                case "PAYROLL_COST_ANALYSIS":
                    result = await ExecuteStoredProcedure<PayrollCostAnalysisDto>("sp_PayrollCostAnalysis",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "EMPLOYEE_PRODUCTIVITY_REPORT":
                    result = await ExecuteStoredProcedure<EmployeeProductivityDto>("sp_EmployeeProductivityReport",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "ATTENDANCE_ANALYSIS":
                    result = await ExecuteStoredProcedure<EmployeeProductivityDto>("sp_AttendanceAnalysis",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "PROJECT_PROFITABILITY_MATRIX":
                    result = await ExecuteStoredProcedure<ProjectProfitabilityMatrixDto>("sp_ProjectProfitabilityMatrix",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "RISK_ASSESSMENT_REPORT":
                    return await GenerateRiskAssessmentReport(request);
                case "INVENTORY_MOVEMENT":
                    result = await GenerateInventoryMovement(request);
                    break;
                case "PURCHASE_SUPPLIER":
                    result = await ExecuteStoredProcedure<PurchaseBySupplierResultDto>("sp_PurchaseBySupplier",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "EXPENSE_ANALYSIS":
                    result = await ExecuteStoredProcedure<ExpenseAnalysisResultDto>("sp_ExpenseAnalysis",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "SLOW_MOVING_INV":
                    result = await ExecuteStoredProcedure<SlowMovingItemResultDto>("sp_SlowMovingInventory",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@DaysThreshold", int.Parse(request.Parameters.ContainsKey("daysThreshold") ? request.Parameters["daysThreshold"] : "90")));
                    break;
                case "CUSTOMER_STATEMENT":
                    // Requires CustomerId
                    if (!request.Parameters.ContainsKey("customerId")) throw new ArgumentException("customerId required");
                    result = await ExecuteStoredProcedure<StatementResultDto>("sp_CustomerStatement",
                       new SqlParameter("@CompanyID", request.CompanyId),
                       new SqlParameter("@CustomerId", int.Parse(request.Parameters["customerId"])),
                       new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                       new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "SUPPLIER_STATEMENT":
                    // Requires SupplierId
                    if (!request.Parameters.ContainsKey("supplierId")) throw new ArgumentException("supplierId required");
                    result = await ExecuteStoredProcedure<StatementResultDto>("sp_SupplierStatement",
                       new SqlParameter("@CompanyID", request.CompanyId),
                       new SqlParameter("@SupplierId", int.Parse(request.Parameters["supplierId"])),
                       new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                       new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "DAILY_SALES":
                    result = await ExecuteStoredProcedure<DailySalesResultDto>("sp_DailySales",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "TOP_ITEMS":
                    result = await ExecuteStoredProcedure<TopItemResultDto>("sp_TopSellingItems",
                        new SqlParameter("@CompanyID", request.CompanyId),
                        new SqlParameter("@StartDate", DateTime.Parse(request.Parameters["startDate"])),
                        new SqlParameter("@EndDate", DateTime.Parse(request.Parameters["endDate"])));
                    break;
                case "SALES_BY_CUSTOMER":
                    return await GenerateSalesByCustomer(request);

                default:
                    throw new NotImplementedException($"Report {request.ReportCode} not implemented.");
            }
            return result;
        }

        public async Task<IReadOnlyList<ReportHistoryDto>> GetReportHistoryAsync(int companyId)
        {
            return await Task.FromResult(new List<ReportHistoryDto>()); // Mock implementation
        }

        // --- Report Implementations ---

        private async Task<IReadOnlyList<T>> ExecuteStoredProcedure<T>(string spName, params SqlParameter[] parameters) where T : class
        {
            var parameterValues = parameters.Select(p => p.Value).ToArray();
            var sql = $"CALL {spName}({string.Join(", ", parameterValues.Select((v, i) => "{" + i + "}"))})";
            return await _dbExecutor.RawSqlQueryAsync<T>(sql, parameterValues);
        }

        private async Task<IReadOnlyList<TrialBalanceSPResultDto>> GenerateTrialBalance(ExecuteReportRequest request)
        {
            var startDate = request.Parameters.TryGetValue("startDate", out var sd)
                ? DateTime.Parse(sd)
                : DateTime.Now.AddYears(-1);
            var endDate = request.Parameters.TryGetValue("endDate", out var ed)
                ? DateTime.Parse(ed)
                : DateTime.Now;

            return await _dbExecutor.RawSqlQueryAsync<TrialBalanceSPResultDto>(
                "CALL sp_TrialBalance({0}, {1}, {2})",
                request.CompanyId, startDate, endDate);
        }

        private async Task<IReadOnlyList<AgingSPResultDto>> GenerateAgingReceivable(ExecuteReportRequest request)
        {
            var asOfDate = request.Parameters.TryGetValue("asOfDate", out var aod)
                ? DateTime.Parse(aod)
                : DateTime.Now;

            return await _dbExecutor.RawSqlQueryAsync<AgingSPResultDto>(
                "CALL sp_AgingReceivable({0}, {1})",
                request.CompanyId, asOfDate);
        }

        private async Task<List<BudgetAnalysisReportDto>> GenerateBudgetVariance(ExecuteReportRequest request)
        {
            var budgets = await _budgetRepository.ListAllAsync();
            // Filter by Project if provided in params
            if (request.Parameters.TryGetValue("projectId", out string pid) && int.TryParse(pid, out int projectId))
            {
                budgets = budgets.Where(b => b.ProjectId == projectId).ToList();
            }

            return budgets.Select(b => new BudgetAnalysisReportDto
            {
                ItemName = $"Project {b.ProjectId} - Year {b.BudgetYear}",
                BudgetAmount = b.BudgetAmount,
                ActualAmount = b.ActualAmount,
                VarianceAmount = b.Variance,
                VariancePercentage = b.BudgetAmount == 0 ? 0 : (b.Variance / b.BudgetAmount) * 100,
                Status = b.Variance >= 0 ? "Under Budget" : "Over Budget"
            }).ToList();
        }

        // ============================================
        // Advanced Reports Implementation
        // ============================================

        public async Task<IReadOnlyList<SalesMonthlyReportDto>> GetSalesMonthlyReportAsync(int companyId, int year, int? month = null)
        {
            var result = await _dbExecutor.RawSqlQueryAsync<SalesMonthlyReportDto>(
                "CALL sp_SalesMonthlyReport {0}, @Year = {1}, @Month = {2}",
                companyId, year, month);
            return result ?? new List<SalesMonthlyReportDto>();
        }

        public async Task<IReadOnlyList<OperatingExpensesReportDto>> GetOperatingExpensesReportAsync(int companyId, DateTime startDate, DateTime endDate)
        {
            var result = await _dbExecutor.RawSqlQueryAsync<OperatingExpensesReportDto>(
                "CALL sp_OperatingExpensesReport {0}, {1}, {2}",
                companyId, startDate, endDate);
            return result;
        }

        public async Task<KPIReportDto> GetKPIReportAsync(int companyId, DateTime startDate, DateTime endDate)
        {
            var result = await _dbExecutor.RawSqlFirstOrDefaultAsync<KPIReportDto>(
                "CALL sp_KPIReport {0}, {1}, {2}",
                companyId, startDate, endDate);
            return result ?? new KPIReportDto();
        }

        public async Task<IReadOnlyList<RevenueByProjectReportDto>> GetRevenueByProjectReportAsync(int companyId, DateTime startDate, DateTime endDate)
        {
            var result = await _dbExecutor.RawSqlQueryAsync<RevenueByProjectReportDto>(
                "CALL sp_RevenueByProjectReport {0}, {1}, {2}",
                companyId, startDate, endDate);
            return result;
        }

        public async Task<IReadOnlyList<SlowMovingInventoryReportDto>> GetSlowMovingInventoryReportAsync(int companyId, int daysThreshold = 90)
        {
            var result = await _dbExecutor.RawSqlQueryAsync<SlowMovingInventoryReportDto>(
                "CALL sp_SlowMovingInventoryReport {0}, @DaysThreshold = {1}",
                companyId, daysThreshold);
            return result;
        }

        // ============================================
        // 20 Advanced Financial Reports Implementation
        // ============================================

        // 1. Balance Sheet (قائمة المركز المالي)
        private async Task<IReadOnlyList<BalanceSheetSPResultDto>> GenerateBalanceSheet(ExecuteReportRequest request)
        {
            var asOfDate = request.Parameters.TryGetValue("asOfDate", out var aod)
                ? DateTime.Parse(aod)
                : DateTime.Now;

            return await _dbExecutor.RawSqlQueryAsync<BalanceSheetSPResultDto>(
                "CALL sp_BalanceSheet({0}, {1})",
                request.CompanyId, asOfDate);
        }

        // 2. Income Statement (قائمة الدخل)
        private async Task<IReadOnlyList<IncomeStatementSPResultDto>> GenerateIncomeStatement(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            return await _dbExecutor.RawSqlQueryAsync<IncomeStatementSPResultDto>(
                "CALL sp_IncomeStatement({0}, {1}, {2})",
                request.CompanyId, startDate, endDate);
        }

        private async Task<IncomeStatementDto> GenerateIncomeStatementDto(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            var spItems = await GenerateIncomeStatement(request);
            var revenues = spItems.Where(i => i.AccountType == 4).Sum(i => i.PeriodAmount);
            var expenses = spItems.Where(i => i.AccountType == 5).Sum(i => i.PeriodAmount);
            var netIncome = revenues - expenses;

            var incomeItems = spItems.Select(i => new IncomeStatementItemDto
            {
                AccountCode = i.AccountCode,
                AccountName = i.AccountNameAR ?? i.AccountNameEN ?? "",
                Amount = i.PeriodAmount
            }).ToList();

            return new IncomeStatementDto
            {
                PeriodStart = startDate,
                PeriodEnd = endDate,
                Items = incomeItems,
                Revenues = incomeItems.Where(i => spItems.FirstOrDefault(si => si.AccountCode == i.AccountCode)?.AccountType == 4).ToList(),
                Expenses = incomeItems.Where(i => spItems.FirstOrDefault(si => si.AccountCode == i.AccountCode)?.AccountType == 5).ToList(),
                TotalRevenue = revenues,
                TotalExpenses = expenses,
                NetIncome = netIncome
            };
        }

        // 3. Cash Flow Statement (قائمة التدفقات النقدية)
        private async Task<IReadOnlyList<CashFlowSPResultDto>> GenerateCashFlowStatement(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            return await _dbExecutor.RawSqlQueryAsync<CashFlowSPResultDto>(
                "CALL sp_CashFlowStatement({0}, {1}, {2})",
                request.CompanyId, startDate, endDate);
        }

        // 4. Statement of Changes in Equity (قائمة التغيرات في حقوق الملكية)
        private async Task<EquityChangesStatementDto> GenerateEquityChangesStatement(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            var incomeStatementResult = await GenerateIncomeStatement(request);
            var netIncome = incomeStatementResult.Where(i => i.AccountType == 4).Sum(i => i.PeriodAmount) -
                            incomeStatementResult.Where(i => i.AccountType == 5).Sum(i => i.PeriodAmount);

            // Simplified - would need to track actual equity transactions
            return new EquityChangesStatementDto
            {
                PeriodStart = startDate,
                PeriodEnd = endDate,
                OpeningEquity = 0m,
                NetIncome = netIncome,
                Dividends = 0m,
                CapitalContributions = 0m,
                OtherChanges = 0m,
                ClosingEquity = netIncome,
                Changes = new List<EquityChangeItemDto>()
            };
        }

        // 5. Comparative Balance Sheet (الميزانية المقارنة)
        private async Task<ComparativeBalanceSheetDto> GenerateComparativeBalanceSheet(ExecuteReportRequest request)
        {
            var currentDate = DateTime.Parse(request.Parameters["currentDate"]);
            var previousDate = DateTime.Parse(request.Parameters["previousDate"]);

            var currentRequest = new ExecuteReportRequest
            {
                CompanyId = request.CompanyId,
                Parameters = new Dictionary<string, string> { { "asOfDate", currentDate.ToString("yyyy-MM-dd") } }
            };
            var previousRequest = new ExecuteReportRequest
            {
                CompanyId = request.CompanyId,
                Parameters = new Dictionary<string, string> { { "asOfDate", previousDate.ToString("yyyy-MM-dd") } }
            };

            var currentResult = await GenerateBalanceSheet(currentRequest);
            var previousResult = await GenerateBalanceSheet(previousRequest);

            var items = new List<ComparativeBalanceSheetItemDto>();

            // Asset (1), Liability (2), Equity (3)
            var allAccounts = currentResult.Select(c => c.AccountCode)
                .Union(previousResult.Select(p => p.AccountCode))
                .Distinct();

            foreach (var code in allAccounts)
            {
                var cur = currentResult.FirstOrDefault(c => c.AccountCode == code);
                var prev = previousResult.FirstOrDefault(p => p.AccountCode == code);

                var curAmount = cur?.Balance ?? 0m;
                var prevAmount = prev?.Balance ?? 0m;
                var change = curAmount - prevAmount;
                var changePercent = prevAmount == 0 ? 0m : (change / prevAmount) * 100m;

                items.Add(new ComparativeBalanceSheetItemDto
                {
                    AccountCode = code,
                    AccountName = cur?.AccountNameAR ?? prev?.AccountNameAR ?? "",
                    CurrentAmount = curAmount,
                    PreviousAmount = prevAmount,
                    ChangeAmount = change,
                    ChangePercentage = changePercent,
                    Category = (cur?.AccountType ?? prev?.AccountType) switch
                    {
                        1 => "Asset",
                        2 => "Liability",
                        3 => "Equity",
                        _ => "Unknown"
                    }
                });
            }

            return new ComparativeBalanceSheetDto
            {
                CurrentDate = currentDate,
                PreviousDate = previousDate,
                CurrencyCode = "LYD",
                Items = items
            };
        }

        // 6. Comparative Income Statement (قائمة الدخل المقارنة)
        private async Task<ComparativeIncomeStatementDto> GenerateComparativeIncomeStatement(ExecuteReportRequest request)
        {
            if (!request.Parameters.ContainsKey("currentStartDate") || !request.Parameters.ContainsKey("currentEndDate") ||
                !request.Parameters.ContainsKey("previousStartDate") || !request.Parameters.ContainsKey("previousEndDate"))
            {
                throw new ArgumentException("Missing required parameters: currentStartDate, currentEndDate, previousStartDate, previousEndDate");
            }

            var currentStart = DateTime.Parse(request.Parameters["currentStartDate"]);
            var currentEnd = DateTime.Parse(request.Parameters["currentEndDate"]);
            var previousStart = DateTime.Parse(request.Parameters["previousStartDate"]);
            var previousEnd = DateTime.Parse(request.Parameters["previousEndDate"]);

            var currentRequest = new ExecuteReportRequest
            {
                CompanyId = request.CompanyId,
                Parameters = new Dictionary<string, string>
                {
                    { "startDate", currentStart.ToString("yyyy-MM-dd") },
                    { "endDate", currentEnd.ToString("yyyy-MM-dd") }
                }
            };
            var previousRequest = new ExecuteReportRequest
            {
                CompanyId = request.CompanyId,
                Parameters = new Dictionary<string, string>
                {
                    { "startDate", previousStart.ToString("yyyy-MM-dd") },
                    { "endDate", previousEnd.ToString("yyyy-MM-dd") }
                }
            };

            var currentResult = await GenerateIncomeStatement(currentRequest);
            var previousResult = await GenerateIncomeStatement(previousRequest);

            var items = new List<ComparativeIncomeItemDto>();

            // Revenue (4), Expense (5)
            var allAccounts = currentResult.Select(c => c.AccountCode)
                .Union(previousResult.Select(p => p.AccountCode))
                .Distinct();

            foreach (var code in allAccounts)
            {
                var cur = currentResult.FirstOrDefault(c => c.AccountCode == code);
                var prev = previousResult.FirstOrDefault(p => p.AccountCode == code);

                var curAmount = cur?.PeriodAmount ?? 0m;
                var prevAmount = prev?.PeriodAmount ?? 0m;
                var change = curAmount - prevAmount;
                var changePercent = prevAmount == 0 ? 0m : (change / prevAmount) * 100m;

                items.Add(new ComparativeIncomeItemDto
                {
                    AccountCode = code,
                    AccountName = cur?.AccountNameAR ?? prev?.AccountNameAR ?? "",
                    CurrentAmount = curAmount,
                    PreviousAmount = prevAmount,
                    ChangeAmount = change,
                    ChangePercentage = changePercent,
                    Category = (cur?.AccountType ?? prev?.AccountType) == 4 ? "Revenue" : "Expense"
                });
            }

            var currentTotalRevenue = currentResult.Where(i => i.AccountType == 4).Sum(i => i.PeriodAmount);
            var previousTotalRevenue = previousResult.Where(i => i.AccountType == 4).Sum(i => i.PeriodAmount);
            var currentNetIncome = currentTotalRevenue - currentResult.Where(i => i.AccountType == 5).Sum(i => i.PeriodAmount);
            var previousNetIncome = previousTotalRevenue - previousResult.Where(i => i.AccountType == 5).Sum(i => i.PeriodAmount);

            return new ComparativeIncomeStatementDto
            {
                CurrentPeriodStart = currentStart,
                CurrentPeriodEnd = currentEnd,
                PreviousPeriodStart = previousStart,
                PreviousPeriodEnd = previousEnd,
                CurrencyCode = "LYD",
                Items = items,
                CurrentTotalRevenue = currentTotalRevenue,
                PreviousTotalRevenue = previousTotalRevenue,
                CurrentNetIncome = currentNetIncome,
                PreviousNetIncome = previousNetIncome
            };
        }

        // 7. Cash Flow by Activity (التدفقات النقدية حسب الأنشطة)
        private async Task<CashFlowByActivityDto> GenerateCashFlowByActivity(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            var cashFlowResult = await GenerateCashFlowStatement(request);

            var operatingFlow = cashFlowResult.FirstOrDefault(c => c.Category == "Operating")?.NetAmount ?? 0;
            var investingFlow = cashFlowResult.FirstOrDefault(c => c.Category == "Investing")?.NetAmount ?? 0;
            var financingFlow = cashFlowResult.FirstOrDefault(c => c.Category == "Financing")?.NetAmount ?? 0;

            return new CashFlowByActivityDto
            {
                PeriodStart = startDate,
                PeriodEnd = endDate,
                Activities = new List<ActivityCashFlowDto>
                {
                    new ActivityCashFlowDto
                    {
                        ActivityType = "Operating",
                        Description = "Operating Activities",
                        Inflow = Math.Max(operatingFlow, 0),
                        Outflow = Math.Abs(Math.Min(operatingFlow, 0)),
                        NetFlow = operatingFlow
                    },
                    new ActivityCashFlowDto
                    {
                        ActivityType = "Investing",
                        Description = "Investing Activities",
                        Inflow = Math.Max(investingFlow, 0),
                        Outflow = Math.Abs(Math.Min(investingFlow, 0)),
                        NetFlow = investingFlow
                    },
                    new ActivityCashFlowDto
                    {
                        ActivityType = "Financing",
                        Description = "Financing Activities",
                        Inflow = Math.Max(financingFlow, 0),
                        Outflow = Math.Abs(Math.Min(financingFlow, 0)),
                        NetFlow = financingFlow
                    }
                }
            };
        }

        // 8. Profitability Analysis (تحليل الربحية)
        private async Task<ProfitabilityAnalysisDto> GenerateProfitabilityAnalysis(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            var incomeStatementResult = await GenerateIncomeStatement(request);
            var balanceSheetRequest = new ExecuteReportRequest
            {
                CompanyId = request.CompanyId,
                Parameters = new Dictionary<string, string> { { "asOfDate", endDate.ToString("yyyy-MM-dd") } }
            };
            var balanceSheetResult = await GenerateBalanceSheet(balanceSheetRequest);

            // Asset (1), Liability (2), Equity (3), Revenue (4), Expense (5)
            var revenue = incomeStatementResult.Where(i => i.AccountType == 4).Sum(i => i.PeriodAmount);
            var totalExpenses = incomeStatementResult.Where(i => i.AccountType == 5).Sum(i => i.PeriodAmount);
            var cogs = incomeStatementResult.Where(i => i.AccountType == 5 &&
                ((i.AccountNameEN?.Contains("Cost") ?? false) || i.AccountNameAR.Contains("تكلفة"))).Sum(i => i.PeriodAmount);

            var grossProfit = revenue - cogs;
            var operatingExpenses = totalExpenses - cogs;
            var operatingIncome = grossProfit - operatingExpenses;
            var netIncome = revenue - totalExpenses;

            var totalAssets = balanceSheetResult.Where(b => b.AccountType == 1).Sum(b => b.Balance);
            var totalEquity = balanceSheetResult.Where(b => b.AccountType == 3).Sum(b => b.Balance);

            return new ProfitabilityAnalysisDto
            {
                PeriodStart = startDate,
                PeriodEnd = endDate,
                Revenue = revenue,
                CostOfGoodsSold = cogs,
                GrossProfit = grossProfit,
                GrossProfitMargin = revenue == 0 ? 0 : (grossProfit / revenue) * 100,
                OperatingExpenses = operatingExpenses,
                OperatingIncome = operatingIncome,
                OperatingMargin = revenue == 0 ? 0 : (operatingIncome / revenue) * 100,
                NetIncome = netIncome,
                NetProfitMargin = revenue == 0 ? 0 : (netIncome / revenue) * 100,
                ReturnOnAssets = totalAssets == 0 ? 0 : (netIncome / totalAssets) * 100,
                ReturnOnEquity = totalEquity == 0 ? 0 : (netIncome / totalEquity) * 100
            };
        }

        // 9. Liquidity Analysis (تحليل السيولة)
        private async Task<LiquidityAnalysisDto> GenerateLiquidityAnalysis(ExecuteReportRequest request)
        {
            var asOfDate = request.Parameters.TryGetValue("asOfDate", out var aod)
                ? DateTime.Parse(aod)
                : DateTime.Now;

            var balanceSheetRequest = new ExecuteReportRequest
            {
                CompanyId = request.CompanyId,
                Parameters = new Dictionary<string, string> { { "asOfDate", asOfDate.ToString("yyyy-MM-dd") } }
            };
            var balanceSheetResult = await GenerateBalanceSheet(balanceSheetRequest);

            var currentAssets = balanceSheetResult.Where(a => a.AccountType == 1 && (
                (a.AccountNameEN?.Contains("Cash") ?? false) ||
                (a.AccountNameEN?.Contains("Bank") ?? false) ||
                (a.AccountNameEN?.Contains("Receivable") ?? false) ||
                (a.AccountNameEN?.Contains("Inventory") ?? false) ||
                a.AccountNameAR.Contains("نقد") ||
                a.AccountNameAR.Contains("بنك") ||
                a.AccountNameAR.Contains("مدين") ||
                a.AccountNameAR.Contains("مخزون"))).Sum(a => a.Balance);

            var currentLiabilities = balanceSheetResult.Where(l => l.AccountType == 2 && (
                (l.AccountNameEN?.Contains("Payable") ?? false) ||
                l.AccountNameAR.Contains("دائن"))).Sum(l => l.Balance);

            var quickAssets = balanceSheetResult.Where(a => a.AccountType == 1 && (
                (a.AccountNameEN?.Contains("Cash") ?? false) ||
                (a.AccountNameEN?.Contains("Bank") ?? false) ||
                (a.AccountNameEN?.Contains("Receivable") ?? false) ||
                a.AccountNameAR.Contains("نقد") ||
                a.AccountNameAR.Contains("بنك") ||
                a.AccountNameAR.Contains("مدين"))).Sum(a => a.Balance);

            var cashAndEquivalents = balanceSheetResult.Where(a => a.AccountType == 1 && (
                (a.AccountNameEN?.Contains("Cash") ?? false) ||
                (a.AccountNameEN?.Contains("Bank") ?? false) ||
                a.AccountNameAR.Contains("نقد") ||
                a.AccountNameAR.Contains("بنك"))).Sum(a => a.Balance);

            return new LiquidityAnalysisDto
            {
                AsOfDate = asOfDate,
                CurrentAssets = currentAssets,
                CurrentLiabilities = currentLiabilities,
                QuickAssets = quickAssets,
                CashAndEquivalents = cashAndEquivalents,
                CurrentRatio = currentLiabilities == 0 ? 0 : (currentAssets / currentLiabilities),
                QuickRatio = currentLiabilities == 0 ? 0 : (quickAssets / currentLiabilities),
                CashRatio = currentLiabilities == 0 ? 0 : (cashAndEquivalents / currentLiabilities),
                WorkingCapital = currentAssets - currentLiabilities
            };
        }

        // 10. Solvency Analysis (تحليل الملاءة المالية)
        private async Task<SolvencyAnalysisDto> GenerateSolvencyAnalysis(ExecuteReportRequest request)
        {
            var asOfDate = request.Parameters.TryGetValue("asOfDate", out var aod)
                ? DateTime.Parse(aod)
                : DateTime.Now;

            var balanceSheetRequest = new ExecuteReportRequest
            {
                CompanyId = request.CompanyId,
                Parameters = new Dictionary<string, string> { { "asOfDate", asOfDate.ToString("yyyy-MM-dd") } }
            };
            var balanceSheetResult = await GenerateBalanceSheet(balanceSheetRequest);

            var totalAssets = balanceSheetResult.Where(b => b.AccountType == 1).Sum(b => b.Balance);
            var totalLiabilities = balanceSheetResult.Where(b => b.AccountType == 2).Sum(b => b.Balance);
            var totalEquity = balanceSheetResult.Where(b => b.AccountType == 3).Sum(b => b.Balance);
            var longTermDebt = balanceSheetResult.Where(l => l.AccountType == 2 &&
                !((l.AccountNameEN?.Contains("Payable") ?? false) || l.AccountNameAR.Contains("دائن"))).Sum(l => l.Balance);

            return new SolvencyAnalysisDto
            {
                AsOfDate = asOfDate,
                TotalAssets = totalAssets,
                TotalLiabilities = totalLiabilities,
                TotalEquity = totalEquity,
                LongTermDebt = longTermDebt,
                DebtToEquityRatio = totalEquity == 0 ? 0 : (totalLiabilities / totalEquity),
                DebtToAssetsRatio = totalAssets == 0 ? 0 : (totalLiabilities / totalAssets),
                EquityRatio = totalAssets == 0 ? 0 : (totalEquity / totalAssets),
                TimesInterestEarned = 0 // Would need interest expense data
            };
        }

        // 11. Consolidated Balance Sheet (الميزانية المجمعة)
        private async Task<ConsolidatedBalanceSheetDto> GenerateConsolidatedBalanceSheet(ExecuteReportRequest request)
        {
            if (!request.Parameters.ContainsKey("consolidationRunId"))
            {
                var runs = await _consolidationService.GetAllConsolidationRunsAsync();
                var latestRun = runs.Where(r => r.Status == ConsolidationStatus.Completed)
                                   .OrderByDescending(r => r.RunDate)
                                   .FirstOrDefault();

                if (latestRun == null)
                    throw new ArgumentException("Missing required parameter: consolidationRunId and no completed consolidation runs were found.");

                return await _consolidationService.GetConsolidatedBalanceSheetAsync(latestRun.Id);
            }

            var consolidationRunId = int.Parse(request.Parameters["consolidationRunId"]);
            return await _consolidationService.GetConsolidatedBalanceSheetAsync(consolidationRunId);
        }

        // 12. Consolidated Income Statement (قائمة الدخل المجمعة)
        private async Task<ConsolidatedIncomeStatementDto> GenerateConsolidatedIncomeStatement(ExecuteReportRequest request)
        {
            if (!request.Parameters.ContainsKey("consolidationRunId"))
            {
                var runs = await _consolidationService.GetAllConsolidationRunsAsync();
                var latestRun = runs.Where(r => r.Status == ConsolidationStatus.Completed)
                                   .OrderByDescending(r => r.RunDate)
                                   .FirstOrDefault();

                if (latestRun == null)
                    throw new ArgumentException("Missing required parameter: consolidationRunId and no completed consolidation runs were found.");

                return await _consolidationService.GetConsolidatedIncomeStatementAsync(latestRun.Id);
            }

            var consolidationRunId = int.Parse(request.Parameters["consolidationRunId"]);
            return await _consolidationService.GetConsolidatedIncomeStatementAsync(consolidationRunId);
        }

        // 13. Accounts Receivable Aging (تعمير الذمم المدينة - مفصل)
        private async Task<IReadOnlyList<AgingSPResultDto>> GenerateAccountsReceivableAging(ExecuteReportRequest request)
        {
            var asOfDate = request.Parameters.TryGetValue("asOfDate", out var aod)
                ? DateTime.Parse(aod)
                : DateTime.Now;

            return await _dbExecutor.RawSqlQueryAsync<AgingSPResultDto>(
                "CALL sp_AgingReceivable {0}, {1}",
                request.CompanyId, asOfDate);
        }

        // 14. Accounts Payable Aging (تعمير الذمم الدائنة)
        private async Task<IReadOnlyList<AgingSPResultDto>> GenerateAccountsPayableAging(ExecuteReportRequest request)
        {
            var asOfDate = request.Parameters.TryGetValue("asOfDate", out var aod)
                ? DateTime.Parse(aod)
                : DateTime.Now;

            return await _dbExecutor.RawSqlQueryAsync<AgingSPResultDto>(
                "CALL sp_AgingPayable {0}, {1}",
                request.CompanyId, asOfDate);
        }

        // 15. Inventory Valuation Report (تقييم المخزون)
        private async Task<InventoryValuationDto> GenerateInventoryValuation(ExecuteReportRequest request)
        {
            var asOfDate = request.Parameters.TryGetValue("asOfDate", out var aod)
                ? DateTime.Parse(aod)
                : DateTime.Now;

            var inventoryItems = await _inventoryRepository.ListAllAsync();
            var filteredItems = inventoryItems.Where(i => i.CompanyId == request.CompanyId && i.IsActive).ToList();

            var items = filteredItems.Select(item => new InventoryValuationItemDto
            {
                ItemId = item.Id,
                ItemCode = item.ItemCode,
                ItemName = item.ItemNameAR ?? item.ItemNameEN ?? "",
                Unit = item.UnitOfMeasure,
                Quantity = item.CurrentStock,
                UnitCost = item.UnitCost,
                TotalCost = item.CurrentStock * item.UnitCost,
                UnitPrice = item.SellingPrice,
                TotalValue = item.CurrentStock * item.SellingPrice,
                Location = "" // Location would need to be tracked separately or via WarehouseId
            }).ToList();

            return new InventoryValuationDto
            {
                AsOfDate = asOfDate,
                ValuationMethod = "Average Cost", // Could be parameterized
                Items = items,
                TotalQuantity = items.Sum(i => i.Quantity),
                TotalCost = items.Sum(i => i.TotalCost),
                TotalValue = items.Sum(i => i.TotalValue)
            };
        }

        // 16. Fixed Assets Register (سجل الأصول الثابتة)
        private async Task<FixedAssetsRegisterDto> GenerateFixedAssetsRegister(ExecuteReportRequest request)
        {
            var asOfDate = request.Parameters.TryGetValue("asOfDate", out var aod)
                ? DateTime.Parse(aod)
                : DateTime.Now;

            var assets = await _fixedAssetRepository.ListAllAsync();
            var depreciations = await _depreciationRepository.ListAllAsync();
            var filteredAssets = assets.Where(a => a.CompanyId == request.CompanyId && a.IsActive).ToList();

            var items = filteredAssets.Select(asset =>
            {
                var accumulatedDepreciation = depreciations
                    .Where(d => d.AssetId == asset.Id && d.DepreciationDate <= asOfDate)
                    .Sum(d => d.DepreciationAmount);

                return new FixedAssetItemDto
                {
                    AssetId = asset.Id,
                    AssetCode = asset.AssetCode,
                    AssetName = asset.AssetNameAR ?? asset.AssetNameEN ?? "",
                    AssetType = asset.AssetType.ToString(),
                    PurchaseDate = asset.PurchaseDate,
                    PurchaseCost = asset.PurchaseCost,
                    AccumulatedDepreciation = accumulatedDepreciation,
                    BookValue = asset.CurrentBookValue,
                    UsefulLife = asset.UsefulLife,
                    DepreciationMethod = asset.DepreciationMethod.ToString(),
                    Location = asset.Location ?? "",
                    CostCenter = asset.CostCenter?.CostCenterName ?? ""
                };
            }).ToList();

            return new FixedAssetsRegisterDto
            {
                AsOfDate = asOfDate,
                Assets = items,
                TotalPurchaseCost = items.Sum(a => a.PurchaseCost),
                TotalAccumulatedDepreciation = items.Sum(a => a.AccumulatedDepreciation),
                TotalBookValue = items.Sum(a => a.BookValue)
            };
        }

        // 17. Depreciation Schedule (جدول الإهلاك)
        private async Task<DepreciationScheduleDto> GenerateDepreciationSchedule(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            var depreciations = await _depreciationRepository.ListAllAsync();
            var journals = await _journalRepository.ListAllAsync();
            var assets = await _fixedAssetRepository.ListAllAsync();

            var filteredDepreciations = depreciations.Where(d =>
                d.DepreciationDate >= startDate &&
                d.DepreciationDate <= endDate).ToList();

            var items = filteredDepreciations.Select(dep =>
            {
                var asset = assets.FirstOrDefault(a => a.Id == dep.AssetId);
                var journal = journals.FirstOrDefault(j => j.Id == dep.JournalId);

                return new DepreciationScheduleItemDto
                {
                    AssetId = dep.AssetId,
                    AssetCode = asset?.AssetCode ?? "",
                    AssetName = asset?.AssetNameAR ?? asset?.AssetNameEN ?? "",
                    DepreciationDate = dep.DepreciationDate,
                    DepreciationAmount = dep.DepreciationAmount,
                    AccumulatedDepreciation = dep.AccumulatedDepreciation,
                    BookValue = asset?.CurrentBookValue ?? 0m,
                    JournalNumber = journal?.JournalNumber ?? ""
                };
            }).ToList();

            return new DepreciationScheduleDto
            {
                PeriodStart = startDate,
                PeriodEnd = endDate,
                Items = items,
                TotalDepreciation = items.Sum(i => i.DepreciationAmount)
            };
        }

        // 18. Tax Report (تقرير الضريبي)
        private async Task<IReadOnlyList<TaxReportSPResultDto>> GenerateTaxReport(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            return await _dbExecutor.RawSqlQueryAsync<TaxReportSPResultDto>(
                "CALL sp_TaxReport {0}, {1}, {2}",
                request.CompanyId, startDate, endDate);
        }

        // 19. General Ledger (دفتر الأستاذ العام)
        private async Task<object> GenerateGeneralLedger(ExecuteReportRequest request)
        {
            if (!request.Parameters.ContainsKey("accountId") || !request.Parameters.ContainsKey("startDate") || !request.Parameters.ContainsKey("endDate"))
            {
                throw new ArgumentException("Missing required parameters: accountId, startDate, endDate");
            }

            var accountId = int.Parse(request.Parameters["accountId"]);
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            var account = await _accountRepository.GetByIdAsync(accountId);

            var entries = await _dbExecutor.RawSqlQueryAsync<GeneralLedgerSPResultDto>(
                "CALL sp_GeneralLedger {0}, {1}, @StartDate = {2}, @EndDate = {3}",
                request.CompanyId, accountId, startDate, endDate);

            // Fetch opening balance separately or calculate it
            // For now, we'll use a raw query to get it
            var openingBalanceResult = await _dbExecutor.RawSqlQueryAsync<OpeningBalanceDto>(
                @"SELECT IFNULL(SUM(CASE WHEN A.AccountNature = 0 THEN (ED.DebitAmount - ED.CreditAmount) ELSE (ED.CreditAmount - ED.DebitAmount) END), 0) AS OpeningBalance
                  FROM ChartOfAccounts A
                  JOIN EntryDetails ED ON A.Id = ED.AccountId
                  JOIN GeneralJournals J ON ED.JournalId = J.Id
                  WHERE A.Id = {0} AND J.JournalDate < {1} AND (J.Posted = 1 OR J.Posted IS NULL)",
                accountId, startDate);

            decimal openingBalance = openingBalanceResult.FirstOrDefault()?.OpeningBalance ?? 0;

            var resultEntries = entries.Select(e => new GeneralLedgerEntryDto
            {
                EntryDate = e.JournalDate,
                JournalNumber = e.JournalNumber,
                Description = e.Description ?? "",
                ReferenceNumber = "", // Might need to add to SP if needed
                DebitAmount = e.DebitAmount,
                CreditAmount = e.CreditAmount,
                RunningBalance = e.RunningBalance
            }).ToList();

            return new GeneralLedgerDto
            {
                AccountId = accountId,
                AccountCode = account?.AccountCode ?? "",
                AccountName = account?.AccountNameAR ?? account?.AccountNameEN ?? "",
                PeriodStart = startDate,
                PeriodEnd = endDate,
                OpeningBalance = openingBalance,
                Entries = resultEntries,
                TotalDebit = resultEntries.Sum(e => e.DebitAmount),
                TotalCredit = resultEntries.Sum(e => e.CreditAmount),
                ClosingBalance = resultEntries.LastOrDefault()?.RunningBalance ?? openingBalance
            };
        }

        private class OpeningBalanceDto
        {
            public decimal OpeningBalance { get; set; }
        }

        private async Task<IReadOnlyList<InventoryMovementSPResultDto>> GenerateInventoryMovement(ExecuteReportRequest request)
        {
            if (!request.Parameters.ContainsKey("itemId") || !request.Parameters.ContainsKey("startDate") || !request.Parameters.ContainsKey("endDate"))
            {
                throw new ArgumentException("Missing required parameters: itemId, startDate, endDate");
            }

            var itemId = int.Parse(request.Parameters["itemId"]);
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            return await _dbExecutor.RawSqlQueryAsync<InventoryMovementSPResultDto>(
                "CALL sp_InventoryMovement {0}, @ItemID = {1}, @StartDate = {2}, @EndDate = {3}",
                request.CompanyId, itemId, startDate, endDate);
        }

        private async Task<IReadOnlyList<SalesByCustomerSPResultDto>> GenerateSalesByCustomer(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            return await _dbExecutor.RawSqlQueryAsync<SalesByCustomerSPResultDto>(
                "CALL sp_SalesByCustomer {0}, {1}, {2}",
                request.CompanyId, startDate, endDate);
        }

        // 20. Journal Entries Report (تقرير القيود اليومية)
        private async Task<JournalEntriesReportDto> GenerateJournalEntriesReport(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            var journals = await _journalRepository.ListAllAsync();
            var entryDetails = await _entryDetailRepository.ListAllAsync();
            var accounts = await _accountRepository.ListAllAsync();

            var filteredJournals = journals.Where(j =>
                j.JournalDate >= startDate &&
                j.JournalDate <= endDate &&
                j.CompanyId == request.CompanyId).ToList();

            var entries = filteredJournals.Select(journal =>
            {
                var details = entryDetails.Where(ed => ed.JournalId == journal.Id).ToList();
                var detailDtos = details.Select(d =>
                {
                    var account = accounts.FirstOrDefault(a => a.Id == d.AccountId);
                    return new JournalEntryDetailDto
                    {
                        AccountCode = account?.AccountCode ?? "",
                        AccountName = account?.AccountNameEN ?? account?.AccountNameAR ?? "",
                        Description = d.Description ?? "",
                        DebitAmount = d.DebitAmount,
                        CreditAmount = d.CreditAmount
                    };
                }).ToList();

                return new JournalEntryReportItemDto
                {
                    JournalId = journal.Id,
                    JournalNumber = journal.JournalNumber,
                    JournalDate = journal.JournalDate,
                    JournalType = journal.Type.ToString(),
                    Description = journal.Description ?? "",
                    ReferenceNumber = journal.ReferenceNumber ?? "",
                    Posted = journal.Posted,
                    PostedDate = journal.PostedDate,
                    Details = detailDtos,
                    TotalDebit = details.Sum(d => d.DebitAmount),
                    TotalCredit = details.Sum(d => d.CreditAmount)
                };
            }).ToList();

            return new JournalEntriesReportDto
            {
                PeriodStart = startDate,
                PeriodEnd = endDate,
                Entries = entries,
                TotalEntries = entries.Count,
                TotalDebit = entries.Sum(e => e.TotalDebit),
                TotalCredit = entries.Sum(e => e.TotalCredit)
            };
        }

        // ============================================================================
        // NEW ADVANCED REPORTS IMPLEMENTATIONS (21-40)
        // ============================================================================

        private async Task<IReadOnlyList<CustomerProfitabilityReportDto>> GenerateCustomerProfitabilityReport(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            // Get all customers with their invoice data
            var customers = await _customerRepository.ListAsync();
            var customerInvoices = await _invoiceRepository.ListAsync();

            var reportData = new List<CustomerProfitabilityReportDto>();

            foreach (var customer in customers)
            {
                var customerInvoicesData = customerInvoices.Where(i => i.CustomerId == customer.Id).ToList();
                var totalRevenue = customerInvoicesData.Sum(i => i.NetAmount);
                var totalCost = customerInvoicesData.Sum(i => i.TotalAmount - i.NetAmount); // Simplified cost calculation
                var netProfit = totalRevenue - totalCost;
                var profitMargin = totalRevenue > 0 ? (netProfit / totalRevenue) * 100 : 0;

                reportData.Add(new CustomerProfitabilityReportDto
                {
                    CustomerCode = customer.CustomerCode,
                    CustomerName = customer.CustomerName,
                    TotalRevenue = totalRevenue,
                    TotalCost = totalCost,
                    NetProfit = netProfit,
                    ProfitMargin = profitMargin,
                    InvoiceCount = customerInvoicesData.Count,
                    AverageInvoiceValue = customerInvoicesData.Any() ? customerInvoicesData.Average(i => i.NetAmount) : 0
                });
            }

            return reportData.OrderByDescending(r => r.NetProfit).ToList();
        }

        private async Task<object> GenerateSupplierPerformanceReport(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            var suppliers = await _supplierRepository.ListAsync();
            var supplierInvoices = await _supplierInvoiceRepository.ListAsync();

            var reportData = new List<SupplierPerformanceReportDto>();

            foreach (var supplier in suppliers)
            {
                var supplierInvoicesData = supplierInvoices.Where(i => i.SupplierId == supplier.Id).ToList();
                var totalPurchases = supplierInvoicesData.Sum(i => i.NetAmount);
                var averagePaymentDays = supplierInvoicesData.Any() ?
                    supplierInvoicesData.Average(i => (i.PaymentDate ?? i.DueDate) > i.InvoiceDate ?
                        ((i.PaymentDate ?? i.DueDate) - i.InvoiceDate).Days : 0) : 0;

                reportData.Add(new SupplierPerformanceReportDto
                {
                    SupplierCode = supplier.SupplierCode,
                    SupplierName = supplier.SupplierName,
                    TotalPurchases = totalPurchases,
                    InvoiceCount = supplierInvoicesData.Count,
                    AveragePaymentDays = (decimal)averagePaymentDays,
                    OnTimePaymentRate = supplierInvoicesData.Count > 0 ?
                        (supplierInvoicesData.Count(i => i.PaymentDate <= i.DueDate) * 100.0m / supplierInvoicesData.Count) : 0
                });
            }

            return reportData.OrderByDescending(r => r.TotalPurchases).ToList();
        }

        private async Task<object> GenerateProjectCostAnalysisReport(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            // This would require project cost tracking implementation
            // For now, return mock data structure
            return new List<ProjectCostAnalysisReportDto>
            {
                new ProjectCostAnalysisReportDto {
                    ProjectCode = "PROJ-001",
                    ProjectName = "مشروع تجريبي",
                    BudgetedCost = 100000,
                    ActualCost = 85000,
                    VarianceAmount = 15000,
                    VariancePercentage = 15,
                    CostEfficiency = 85
                }
            };
        }

        private async Task<object> GenerateEmployeeCostReport(ExecuteReportRequest request)
        {
            var year = int.Parse(request.Parameters["year"]);

            // This would require employee cost tracking implementation
            return new EmployeeCostReportDto
            {
                Year = year,
                TotalSalaryCost = 500000,
                TotalBenefitsCost = 100000,
                TotalTrainingCost = 25000,
                TotalEmployeeCost = 625000,
                CostPerEmployee = 62500,
                EmployeeCount = 10
            };
        }

        private async Task<object> GenerateBankReconciliationSummaryReport(ExecuteReportRequest request)
        {
            var bankAccounts = await _bankAccountRepository.ListAsync();

            var reportData = new List<BankReconciliationSummaryDto>();

            foreach (var account in bankAccounts)
            {
                // This would require bank reconciliation data
                reportData.Add(new BankReconciliationSummaryDto
                {
                    AccountNumber = account.AccountNumber,
                    BankName = account.BankName,
                    BookBalance = account.CurrentBalance,
                    BankBalance = account.CurrentBalance, // Simplified
                    OutstandingChecks = 5000,
                    OutstandingDeposits = 2000,
                    ReconciledBalance = account.CurrentBalance - 3000
                });
            }

            return reportData;
        }

        private async Task<object> GenerateCashPositionReport(ExecuteReportRequest request)
        {
            var asOfDate = DateTime.Parse(request.Parameters["asOfDate"]);

            // Get cash and cash equivalents
            var cashAccounts = await _accountRepository.ListAsync();
            var totalCash = cashAccounts.Sum(a => a.CurrentBalance);

            // Get receivables due within 30 days
            var receivables = await _customerRepository.ListAsync();
            var totalReceivables30 = receivables.Sum(c => c.CurrentBalance); // Simplified

            return new CashPositionReportDto
            {
                AsOfDate = asOfDate,
                TotalCash = totalCash,
                Receivables30Days = totalReceivables30,
                Payables30Days = 25000, // Mock data
                NetCashPosition = totalCash - 25000,
                CashRatio = totalCash > 0 ? (totalCash / (totalCash + totalReceivables30)) * 100 : 0
            };
        }

        private async Task<object> GenerateWorkingCapitalAnalysisReport(ExecuteReportRequest request)
        {
            // Working Capital = Current Assets - Current Liabilities
            return new WorkingCapitalAnalysisDto
            {
                CurrentAssets = 500000,
                CurrentLiabilities = 300000,
                WorkingCapital = 200000,
                WorkingCapitalRatio = 1.67m,
                CurrentRatio = 1.67m,
                QuickRatio = 1.25m,
                CashRatio = 0.3m
            };
        }

        private async Task<object> GenerateReturnOnAssetsReport(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            // ROA = Net Income / Total Assets
            var netIncome = 100000; // Mock data
            var totalAssets = 1000000; // Mock data

            return new RatioAnalysisDto
            {
                RatioName = "Return on Assets (ROA)",
                RatioValue = (netIncome * 100.0m) / totalAssets,
                Benchmark = 5.0m,
                Trend = "Stable",
                Period = $"{startDate:yyyy-MM} to {endDate:yyyy-MM}"
            };
        }

        private async Task<object> GenerateReturnOnEquityReport(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            // ROE = Net Income / Shareholder's Equity
            var netIncome = 100000; // Mock data
            var shareholdersEquity = 500000; // Mock data

            return new RatioAnalysisDto
            {
                RatioName = "Return on Equity (ROE)",
                RatioValue = (netIncome * 100.0m) / shareholdersEquity,
                Benchmark = 10.0m,
                Trend = "Increasing",
                Period = $"{startDate:yyyy-MM} to {endDate:yyyy-MM}"
            };
        }

        private async Task<object> GenerateDebtToEquityRatioReport(ExecuteReportRequest request)
        {
            // Debt to Equity = Total Liabilities / Shareholder's Equity
            var totalLiabilities = 300000; // Mock data
            var shareholdersEquity = 500000; // Mock data

            return new RatioAnalysisDto
            {
                RatioName = "Debt to Equity Ratio",
                RatioValue = totalLiabilities * 100.0m / shareholdersEquity,
                Benchmark = 100.0m,
                Trend = "Stable",
                Period = "Current Period"
            };
        }

        private async Task<object> GenerateGrossMarginAnalysisReport(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            // Gross Margin = (Revenue - COGS) / Revenue
            var revenue = 1000000; // Mock data
            var cogs = 600000; // Mock data

            return new MarginAnalysisDto
            {
                MarginType = "Gross Margin",
                Revenue = revenue,
                Cost = cogs,
                MarginAmount = revenue - cogs,
                MarginPercentage = ((revenue - cogs) * 100.0m) / revenue,
                Period = $"{startDate:yyyy-MM} to {endDate:yyyy-MM}"
            };
        }

        private async Task<object> GenerateOperatingMarginAnalysisReport(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            // Operating Margin = Operating Income / Revenue
            var revenue = 1000000; // Mock data
            var operatingIncome = 150000; // Mock data

            return new MarginAnalysisDto
            {
                MarginType = "Operating Margin",
                Revenue = revenue,
                Cost = revenue - operatingIncome,
                MarginAmount = operatingIncome,
                MarginPercentage = (operatingIncome * 100.0m) / revenue,
                Period = $"{startDate:yyyy-MM} to {endDate:yyyy-MM}"
            };
        }

        private async Task<object> GenerateNetProfitMarginReport(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            // Net Profit Margin = Net Income / Revenue
            var revenue = 1000000; // Mock data
            var netIncome = 100000; // Mock data

            return new MarginAnalysisDto
            {
                MarginType = "Net Profit Margin",
                Revenue = revenue,
                Cost = revenue - netIncome,
                MarginAmount = netIncome,
                MarginPercentage = (decimal)((netIncome * 100.0) / revenue),
                Period = $"{startDate:yyyy-MM} to {endDate:yyyy-MM}"
            };
        }

        private async Task<object> GenerateAssetTurnoverRatioReport(ExecuteReportRequest request)
        {
            // Asset Turnover = Revenue / Average Total Assets
            var revenue = 2000000; // Mock data
            var averageAssets = 1500000; // Mock data

            return new RatioAnalysisDto
            {
                RatioName = "Asset Turnover Ratio",
                RatioValue = revenue / averageAssets,
                Benchmark = 1.5m,
                Trend = "Stable",
                Period = "Current Year"
            };
        }

        private async Task<object> GenerateInventoryTurnoverRatioReport(ExecuteReportRequest request)
        {
            // Inventory Turnover = COGS / Average Inventory
            var cogs = 1200000; // Mock data
            var averageInventory = 200000; // Mock data

            return new RatioAnalysisDto
            {
                RatioName = "Inventory Turnover Ratio",
                RatioValue = cogs / averageInventory,
                Benchmark = 6.0m,
                Trend = "Improving",
                Period = "Current Year"
            };
        }

        private async Task<object> GenerateAccountsReceivableTurnoverReport(ExecuteReportRequest request)
        {
            // AR Turnover = Net Credit Sales / Average Accounts Receivable
            var netCreditSales = 1500000; // Mock data
            var averageReceivables = 200000; // Mock data

            return new RatioAnalysisDto
            {
                RatioName = "Accounts Receivable Turnover",
                RatioValue = netCreditSales / averageReceivables,
                Benchmark = 8.0m,
                Trend = "Stable",
                Period = "Current Year"
            };
        }

        private async Task<object> GenerateAccountsPayableTurnoverReport(ExecuteReportRequest request)
        {
            // AP Turnover = Total Supplier Purchases / Average Accounts Payable
            var totalPurchases = 1000000; // Mock data
            var averagePayables = 150000; // Mock data

            return new RatioAnalysisDto
            {
                RatioName = "Accounts Payable Turnover",
                RatioValue = totalPurchases / averagePayables,
                Benchmark = 6.0m,
                Trend = "Stable",
                Period = "Current Year"
            };
        }

        private async Task<object> GenerateCashConversionCycleReport(ExecuteReportRequest request)
        {
            // CCC = DIO + DSO - DPO
            var dio = 30; // Days Inventory Outstanding
            var dso = 45; // Days Sales Outstanding
            var dpo = 30; // Days Payable Outstanding

            return new CashConversionCycleDto
            {
                DaysInventoryOutstanding = dio,
                DaysSalesOutstanding = dso,
                DaysPayableOutstanding = dpo,
                CashConversionCycle = dio + dso - dpo,
                Efficiency = (dio + dso - dpo) <= 30 ? 1 : (dio + dso - dpo) <= 60 ? 2 : 3
            };
        }

        private async Task<object> GenerateCustomerAcquisitionCostReport(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            // CAC = Total Sales & Marketing Costs / Number of New Customers Acquired
            var marketingCosts = 50000; // Mock data
            var newCustomers = 100; // Mock data

            return new CustomerMetricsDto
            {
                MetricName = "Customer Acquisition Cost (CAC)",
                Value = marketingCosts / newCustomers,
                Period = $"{startDate:yyyy-MM} to {endDate:yyyy-MM}",
                Benchmark = 300,
                Status = (marketingCosts / newCustomers) <= 300 ? "Excellent" : (marketingCosts / newCustomers) <= 500 ? "Good" : "High"
            };
        }

        private async Task<object> GenerateCustomerLifetimeValueReport(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            // CLV = Average Order Value × Purchase Frequency × Customer Lifespan
            var avgOrderValue = 500; // Mock data
            var purchaseFrequency = 12; // Mock data (monthly)
            var customerLifespan = 3; // Mock data (years)

            return new CustomerMetricsDto
            {
                MetricName = "Customer Lifetime Value (CLV)",
                Value = avgOrderValue * purchaseFrequency * customerLifespan,
                Period = $"{startDate:yyyy-MM} to {endDate:yyyy-MM}",
                Benchmark = 15000,
                Status = (avgOrderValue * purchaseFrequency * customerLifespan) >= 15000 ? "Excellent" : "Needs Improvement"
            };
        }

        private async Task<object> GeneratePayrollCostAnalysisReport(ExecuteReportRequest request)
        {
            var year = int.Parse(request.Parameters["year"]);

            return new PayrollCostAnalysisDto
            {
                Year = year,
                TotalSalaries = 400000,
                TotalBenefits = 80000,
                TotalTaxes = 60000,
                TotalPayrollCost = 540000,
                CostAsPercentageOfRevenue = (decimal)25.0,
                AverageSalary = 54000,
                EmployeeCount = 10
            };
        }

        private async Task<object> GenerateEmployeeProductivityReport(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            // This would require productivity metrics implementation
            return new List<EmployeeProductivityDto>
            {
                new EmployeeProductivityDto {
                    EmployeeName = "أحمد محمد",
                    Department = "المبيعات",
                    ProductivityScore = 85,
                    TasksCompleted = 120,
                    AverageTaskTime =(decimal) 2.5,
                    EfficiencyRating = 10
                }
            };
        }

        private async Task<object> GenerateAttendanceAnalysisReport(ExecuteReportRequest request)
        {
            var startDate = DateTime.Parse(request.Parameters["startDate"]);
            var endDate = DateTime.Parse(request.Parameters["endDate"]);

            return new AttendanceAnalysisDto
            {
                Period = $"{startDate:yyyy-MM} to {endDate:yyyy-MM}",
                TotalWorkingDays = 22,
                TotalPresentDays = 18,
                TotalAbsentDays = 2,
                TotalLateDays = 1,
                AttendanceRate = (decimal)81.8,
                AverageWorkingHours = (decimal)8.5,
                OvertimeHours = 15
            };
        }

        private async Task<object> GenerateProjectProfitabilityMatrixReport(ExecuteReportRequest request)
        {
            // This would require project profitability analysis
            return new List<ProjectProfitabilityMatrixDto>
            {
                new ProjectProfitabilityMatrixDto {
                    ProjectName = "مشروع A",
                    Revenue = 200000,
                    Cost = 150000,
                    Profit = 50000,
                    ProfitMargin = 25,
                    ROI = (decimal)33.3,
                    RiskLevel = "منخفض",
                    Priority = "عالية"
                }
            };
        }

        private async Task<object> GenerateRiskAssessmentReport(ExecuteReportRequest request)
        {
            return new RiskAssessmentReportDto
            {
                AssessmentDate = DateTime.Now,
                OverallRiskLevel = "متوسط",
                FinancialRisks = new List<RiskFactorDto> { new RiskFactorDto { RiskCategory = "Financial", RiskDescription = "Liquidity Risk", RiskScore = 30, ImpactLevel = "Medium", MitigationStrategy = "Maintain reserves" } },
                OperationalRisks = new List<RiskFactorDto> { new RiskFactorDto { RiskCategory = "Operational", RiskDescription = "Process Risk", RiskScore = 20, ImpactLevel = "Low", MitigationStrategy = "Improve processes" } },
                ComplianceRisks = new List<RiskFactorDto> { new RiskFactorDto { RiskCategory = "Compliance", RiskDescription = "Regulatory Risk", RiskScore = 10, ImpactLevel = "Low", MitigationStrategy = "Ensure compliance" } },
                MarketRisks = new List<RiskFactorDto> { new RiskFactorDto { RiskCategory = "Market", RiskDescription = "Market Risk", RiskScore = 20, ImpactLevel = "Medium", MitigationStrategy = "Monitor market" } },
                RiskScore = 65,
                MitigationActions = new List<string> {
                    "تعزيز الرقابة المالية",
                    "تطوير خطط الطوارئ",
                    "تحسين الامتثال التنظيمي"
                }
            };
        }
    }
}
