using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum ConsolidationStatus
    {
        Draft,
        InProgress,
        Completed,
        Approved,
        Rejected
    }

    public enum ConsolidationType
    {
        Monthly,
        Quarterly,
        Yearly,
        Custom
    }

    public class ConsolidationRun : BaseEntity
    {
        public string RunNumber { get; set; } = string.Empty;
        public string RunName { get; set; } = string.Empty;
        public ConsolidationType ConsolidationType { get; set; }
        public DateTime PeriodStartDate { get; set; }
        public DateTime PeriodEndDate { get; set; }
        
        public int HoldingCompanyId { get; set; }
        public Company? HoldingCompany { get; set; }
        
        public ConsolidationStatus Status { get; set; } = ConsolidationStatus.Draft;
        public DateTime? RunDate { get; set; }
        public int? RunByUserId { get; set; }
        public User? RunByUser { get; set; }
        
        public string? Notes { get; set; }
        
        // Navigation properties
        public ICollection<ConsolidationCompany> Companies { get; set; } = new List<ConsolidationCompany>();
        public ICollection<ConsolidationEntry> Entries { get; set; } = new List<ConsolidationEntry>();
        public ICollection<IntercompanyElimination> Eliminations { get; set; } = new List<IntercompanyElimination>();
    }

    public class ConsolidationCompany : BaseEntity
    {
        public int ConsolidationRunId { get; set; }
        public ConsolidationRun? ConsolidationRun { get; set; }
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        
        public string CurrencyCode { get; set; } = string.Empty;
        public decimal ExchangeRate { get; set; } = 1;
        public DateTime ExchangeRateDate { get; set; }
        
        public bool IsIncluded { get; set; } = true;
        public DateTime? ProcessedDate { get; set; }
    }

    public class ConsolidationEntry : BaseEntity
    {
        public int ConsolidationRunId { get; set; }
        public ConsolidationRun? ConsolidationRun { get; set; }
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        
        public int AccountId { get; set; }
        public ChartOfAccount? Account { get; set; }
        
        public decimal LocalAmount { get; set; }
        public decimal ConsolidatedAmount { get; set; }
        public string LocalCurrency { get; set; } = string.Empty;
        public string ConsolidatedCurrency { get; set; } = string.Empty;
        public decimal ExchangeRate { get; set; } = 1;
        
        public DateTime EntryDate { get; set; }
        public string? Description { get; set; }
    }

    public class IntercompanyElimination : BaseEntity
    {
        public int ConsolidationRunId { get; set; }
        public ConsolidationRun? ConsolidationRun { get; set; }
        
        public int FromCompanyId { get; set; }
        public Company? FromCompany { get; set; }
        
        public int ToCompanyId { get; set; }
        public Company? ToCompany { get; set; }
        
        public int AccountId { get; set; }
        public ChartOfAccount? Account { get; set; }
        
        public decimal EliminationAmount { get; set; }
        public string Currency { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        public DateTime EliminationDate { get; set; }
        
        public int? SourceInvoiceId { get; set; }
        public IntercompanyInvoice? SourceInvoice { get; set; }
        
        public int? SourceSettlementId { get; set; }
        public IntercompanySettlement? SourceSettlement { get; set; }
    }

    public class CurrencyRate : BaseEntity
    {
        public string FromCurrency { get; set; } = string.Empty;
        public string ToCurrency { get; set; } = string.Empty;
        public decimal ExchangeRate { get; set; }
        public DateTime RateDate { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        
        public string? Source { get; set; } // Manual, API, etc.
        public bool IsActive { get; set; } = true;
    }
}









