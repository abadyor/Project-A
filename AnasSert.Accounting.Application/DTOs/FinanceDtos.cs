using System;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    // EntryDetail DTOs
    public class EntryDetailDto
    {
        public int Id { get; set; }
        public int JournalId { get; set; }
        public string JournalNumber { get; set; } = string.Empty;
        public int AccountId { get; set; }
        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string AccountNameAR { get; set; } = string.Empty;
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public string? Description { get; set; }
        public int? CostCenterId { get; set; }
        public string? CostCenterName { get; set; }
        public int? ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public int? SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public decimal TaxAmount { get; set; }
        public string? ReferenceNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreateEntryDetailDto
    {
        public int JournalId { get; set; }
        public int AccountId { get; set; }
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public string? Description { get; set; }
        public int? CostCenterId { get; set; }
        public int? ProjectId { get; set; }
        public int? CustomerId { get; set; }
        public int? SupplierId { get; set; }
        public decimal TaxAmount { get; set; }
        public string? ReferenceNumber { get; set; }
    }

    public class UpdateEntryDetailDto
    {
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public string? Description { get; set; }
        public int? CostCenterId { get; set; }
        public int? ProjectId { get; set; }
        public int? CustomerId { get; set; }
        public int? SupplierId { get; set; }
        public decimal TaxAmount { get; set; }
        public string? ReferenceNumber { get; set; }
    }

    // EntryRelationship DTOs
    public class EntryRelationshipDto
    {
        public int Id { get; set; }
        public int SourceEntryId { get; set; }
        public int? SourceJournalId { get; set; }
        public int? SourceEntryDetailId { get; set; }
        public int TargetEntryId { get; set; }
        public int? TargetJournalId { get; set; }
        public int? TargetEntryDetailId { get; set; }
        public string RelationshipType { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreateEntryRelationshipDto
    {
        public int SourceEntryId { get; set; }
        public int? SourceJournalId { get; set; }
        public int? SourceEntryDetailId { get; set; }
        public int TargetEntryId { get; set; }
        public int? TargetJournalId { get; set; }
        public int? TargetEntryDetailId { get; set; }
        public string RelationshipType { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class UpdateEntryRelationshipDto
    {
        public int? SourceJournalId { get; set; }
        public int? SourceEntryDetailId { get; set; }
        public int? TargetJournalId { get; set; }
        public int? TargetEntryDetailId { get; set; }
        public string RelationshipType { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    // Financial Period DTOs
    public class FinancialPeriodDto
    {
        public int Id { get; set; }
        public string PeriodName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public PeriodStatus PeriodStatus { get; set; }
        public int CompanyId { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTime? LastModifiedAt { get; set; }
    }

    public class CreateFinancialPeriodDto
    {
        public string PeriodName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int CompanyId { get; set; }
    }

    public class UpdateFinancialPeriodDto
    {
        public string PeriodName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public PeriodStatus PeriodStatus { get; set; }
        public int CompanyId { get; set; }
    }

    // Closing Entry DTOs
    public class ClosingEntryDto
    {
        public int Id { get; set; }
        public int PeriodId { get; set; }
        public DateTime ClosingDate { get; set; }
        public int? ClosingJournalId { get; set; }
        public string ClosingType { get; set; } = string.Empty;
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTime? LastModifiedAt { get; set; }
    }

    public class CreateClosingEntryDto
    {
        public int PeriodId { get; set; }
        public DateTime ClosingDate { get; set; }
        public int? ClosingJournalId { get; set; }
        public string ClosingType { get; set; } = string.Empty;
    }

    public class UpdateClosingEntryDto
    {
        public int PeriodId { get; set; }
        public DateTime ClosingDate { get; set; }
        public int? ClosingJournalId { get; set; }
        public string ClosingType { get; set; } = string.Empty;
    }

    // Intercompany Settlement DTOs
    public class IntercompanySettlementDto
    {
        public int Id { get; set; }
        public string SettlementNumber { get; set; } = string.Empty;
        public DateTime SettlementDate { get; set; }
        public int FromCompanyId { get; set; }
        public int ToCompanyId { get; set; }
        public decimal SettlementAmount { get; set; }
        public SettlementType SettlementType { get; set; }
        public string? Description { get; set; }
        public SettlementStatus SettlementStatus { get; set; }
        public int? JournalId { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTime? LastModifiedAt { get; set; }
    }

    public class CreateIntercompanySettlementDto
    {
        public string SettlementNumber { get; set; } = string.Empty;
        public DateTime SettlementDate { get; set; }
        public int FromCompanyId { get; set; }
        public int ToCompanyId { get; set; }
        public decimal SettlementAmount { get; set; }
        public SettlementType SettlementType { get; set; }
        public string? Description { get; set; }
    }

    public class UpdateIntercompanySettlementDto
    {
        public string SettlementNumber { get; set; } = string.Empty;
        public DateTime SettlementDate { get; set; }
        public int FromCompanyId { get; set; }
        public int ToCompanyId { get; set; }
        public decimal SettlementAmount { get; set; }
        public SettlementType SettlementType { get; set; }
        public string? Description { get; set; }
        public SettlementStatus SettlementStatus { get; set; }
        public int? JournalId { get; set; }
    }
}
