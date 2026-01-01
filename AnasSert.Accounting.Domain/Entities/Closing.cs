using System;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum SettlementType
    {
        Cash,
        Journal,
        Netting,
        Offset
    }

    public enum SettlementStatus
    {
        Pending,
        Approved,
        Completed,
        Cancelled
    }

    public enum PeriodStatus
    {
        Open,
        Closed,
        Locked
    }

    public enum ClosingType
    {
        Monthly,
        Yearly,
        Interim
    }

    public class IntercompanySettlement : BaseEntity
    {
        public string SettlementNumber { get; set; } = string.Empty;
        
        public int FromCompanyId { get; set; }
        public Company? FromCompany { get; set; }
        
        public int ToCompanyId { get; set; }
        public Company? ToCompany { get; set; }
        
        public DateTime SettlementDate { get; set; }
        public decimal SettlementAmount { get; set; }
        public SettlementType SettlementType { get; set; }
        public string? Description { get; set; }
        public SettlementStatus SettlementStatus { get; set; }
        
        public int? JournalId { get; set; }
        public GeneralJournal? Journal { get; set; }
    }

    public class FinancialPeriod : BaseEntity
    {
        public string PeriodName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public PeriodStatus PeriodStatus { get; set; }
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
    }

    public class ClosingEntry : BaseEntity
    {
        public int PeriodId { get; set; }
        public FinancialPeriod? Period { get; set; }
        
        public DateTime ClosingDate { get; set; }
        public int ClosingJournalId { get; set; }
        public GeneralJournal? ClosingJournal { get; set; }
        public ClosingType ClosingType { get; set; }
    }
}
