using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    // Consolidation Run DTOs
    public class ConsolidationRunDto
    {
        public int Id { get; set; }
        public string RunNumber { get; set; } = string.Empty;
        public string RunName { get; set; } = string.Empty;
        public ConsolidationType ConsolidationType { get; set; }
        public DateTime PeriodStartDate { get; set; }
        public DateTime PeriodEndDate { get; set; }
        public int HoldingCompanyId { get; set; }
        public string? HoldingCompanyName { get; set; }
        public ConsolidationStatus Status { get; set; }
        public DateTime? RunDate { get; set; }
        public int? RunByUserId { get; set; }
        public string? RunByUserName { get; set; }
        public string? Notes { get; set; }
        public List<ConsolidationCompanyDto> Companies { get; set; } = new List<ConsolidationCompanyDto>();
        public List<IntercompanyEliminationDto> Eliminations { get; set; } = new List<IntercompanyEliminationDto>();
    }

    public class CreateConsolidationRunDto
    {
        public string RunName { get; set; } = string.Empty;
        public ConsolidationType ConsolidationType { get; set; }
        public DateTime PeriodStartDate { get; set; }
        public DateTime PeriodEndDate { get; set; }
        public int HoldingCompanyId { get; set; }
        public List<int> CompanyIds { get; set; } = new List<int>();
        public string? Notes { get; set; }
    }

    public class UpdateConsolidationRunDto
    {
        public string RunName { get; set; } = string.Empty;
        public ConsolidationStatus Status { get; set; }
        public string? Notes { get; set; }
    }

    // Consolidation Company DTOs
    public class ConsolidationCompanyDto
    {
        public int Id { get; set; }
        public int ConsolidationRunId { get; set; }
        public int CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public string CurrencyCode { get; set; } = string.Empty;
        public decimal ExchangeRate { get; set; }
        public DateTime ExchangeRateDate { get; set; }
        public bool IsIncluded { get; set; }
        public DateTime? ProcessedDate { get; set; }
    }

    // Consolidation Entry DTOs
    public class ConsolidationEntryDto
    {
        public int Id { get; set; }
        public int ConsolidationRunId { get; set; }
        public int CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public int AccountId { get; set; }
        public string? AccountName { get; set; }
        public string? AccountCode { get; set; }
        public decimal LocalAmount { get; set; }
        public decimal ConsolidatedAmount { get; set; }
        public string LocalCurrency { get; set; } = string.Empty;
        public string ConsolidatedCurrency { get; set; } = string.Empty;
        public decimal ExchangeRate { get; set; }
        public DateTime EntryDate { get; set; }
        public string? Description { get; set; }
    }

    // Intercompany Elimination DTOs
    public class IntercompanyEliminationDto
    {
        public int Id { get; set; }
        public int ConsolidationRunId { get; set; }
        public int FromCompanyId { get; set; }
        public string? FromCompanyName { get; set; }
        public int ToCompanyId { get; set; }
        public string? ToCompanyName { get; set; }
        public int AccountId { get; set; }
        public string? AccountName { get; set; }
        public decimal EliminationAmount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime EliminationDate { get; set; }
        public int? SourceInvoiceId { get; set; }
        public int? SourceSettlementId { get; set; }
    }

    // Currency Rate DTOs
    public class CurrencyRateDto
    {
        public int Id { get; set; }
        public string FromCurrency { get; set; } = string.Empty;
        public string ToCurrency { get; set; } = string.Empty;
        public decimal ExchangeRate { get; set; }
        public DateTime RateDate { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Source { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateCurrencyRateDto
    {
        public string FromCurrency { get; set; } = string.Empty;
        public string ToCurrency { get; set; } = string.Empty;
        public decimal ExchangeRate { get; set; }
        public DateTime RateDate { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? Source { get; set; }
    }

    public class UpdateCurrencyRateDto
    {
        public decimal ExchangeRate { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsActive { get; set; }
    }

    // Consolidated Financial Statement DTOs
    public class ConsolidatedBalanceSheetDto
    {
        public int ConsolidationRunId { get; set; }
        public DateTime AsOfDate { get; set; }
        public string Currency { get; set; } = string.Empty;
        public List<ConsolidatedAccountBalanceDto> Accounts { get; set; } = new List<ConsolidatedAccountBalanceDto>();
        public decimal TotalAssets { get; set; }
        public decimal TotalLiabilities { get; set; }
        public decimal TotalEquity { get; set; }
    }

    public class ConsolidatedIncomeStatementDto
    {
        public int ConsolidationRunId { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public string Currency { get; set; } = string.Empty;
        public List<ConsolidatedAccountBalanceDto> RevenueAccounts { get; set; } = new List<ConsolidatedAccountBalanceDto>();
        public List<ConsolidatedAccountBalanceDto> ExpenseAccounts { get; set; } = new List<ConsolidatedAccountBalanceDto>();
        public decimal TotalRevenue { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetIncome { get; set; }
    }

    public class ConsolidatedAccountBalanceDto
    {
        public int AccountId { get; set; }
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public decimal ConsolidatedAmount { get; set; }
        public List<CompanyAccountBalanceDto> CompanyBreakdown { get; set; } = new List<CompanyAccountBalanceDto>();
    }

    public class CompanyAccountBalanceDto
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public decimal LocalAmount { get; set; }
        public string LocalCurrency { get; set; } = string.Empty;
        public decimal ConsolidatedAmount { get; set; }
        public decimal ExchangeRate { get; set; }
    }
}









