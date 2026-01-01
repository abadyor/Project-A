using System;

namespace AnasSert.Accounting.Application.DTOs
{
    // Sales Monthly Report
    public class SalesMonthlyReportDto
    {
        public int MonthNumber { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public int NumberOfInvoices { get; set; }
        public int NumberOfCustomers { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalTax { get; set; }
        public decimal AverageInvoiceValue { get; set; }
        public decimal MaxInvoiceValue { get; set; }
        public decimal MinInvoiceValue { get; set; }
    }

    // Operating Expenses Report
    public class OperatingExpensesReportDto
    {
        public string ExpenseCategory { get; set; } = string.Empty;
        public int NumberOfAccounts { get; set; }
        public decimal TotalCategoryExpense { get; set; }
        public decimal PercentageOfTotal { get; set; }
    }

    // KPI Report
    public class KPIReportDto
    {
        public decimal Revenue { get; set; }
        public decimal Expenses { get; set; }
        public decimal NetProfit { get; set; }
        public decimal ProfitMargin { get; set; }
        public decimal RevenueGrowth { get; set; }
        public decimal ExpenseGrowth { get; set; }
        public int ActiveCustomers { get; set; }
        public int MonthlyInvoices { get; set; }
        public decimal CashBalance { get; set; }
        public decimal CashCoverageRatio { get; set; }
        public string PerformanceRating { get; set; } = string.Empty;
    }

    // Revenue by Project Report
    public class RevenueByProjectReportDto
    {
        public string ProjectCode { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal ContractValue { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int ProjectStatus { get; set; }
        public int NumberOfInvoices { get; set; }
        public decimal TotalBilled { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalDue { get; set; }
        public decimal CollectionPercentage { get; set; }
        public string ProjectStage { get; set; } = string.Empty;
    }

    // Slow Moving Inventory Report
    public class SlowMovingInventoryReportDto
    {
        public string ItemCode { get; set; } = string.Empty;
        public string ItemNameAR { get; set; } = string.Empty;
        public string UnitOfMeasure { get; set; } = string.Empty;
        public decimal CurrentStock { get; set; }
        public decimal StockValue { get; set; }
        public DateTime? LastMovementDate { get; set; }
        public int DaysSinceLastMovement { get; set; }
        public decimal TotalSoldLastYear { get; set; }
        public string InventoryStatus { get; set; } = string.Empty;
        public decimal DaysOfSupply { get; set; }
    }
}
