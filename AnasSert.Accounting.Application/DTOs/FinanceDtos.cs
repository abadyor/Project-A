using System;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class TaxRateDto
    {
        public int Id { get; set; }
        public string TaxCode { get; set; } = string.Empty;
        public string TaxNameAR { get; set; } = string.Empty;
        public string? TaxNameEN { get; set; }
        public decimal TaxRateValue { get; set; }
        public TaxType TaxType { get; set; }
        public DateTime EffectiveDate { get; set; }
        public bool IsActive { get; set; }
        public int CompanyId { get; set; }
    }

    public class CreateTaxRateDto
    {
        public string TaxCode { get; set; } = string.Empty;
        public string TaxNameAR { get; set; } = string.Empty;
        public string? TaxNameEN { get; set; }
        public decimal TaxRateValue { get; set; }
        public TaxType TaxType { get; set; }
        public DateTime EffectiveDate { get; set; }
        public int CompanyId { get; set; }
    }

    public class UpdateTaxRateDto : CreateTaxRateDto
    {
        public bool IsActive { get; set; }
    }

    public class FinancialPeriodDto
    {
        public int Id { get; set; }
        public string PeriodName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public PeriodStatus PeriodStatus { get; set; }
        public int CompanyId { get; set; }
    }

    public class CreateFinancialPeriodDto
    {
        public string PeriodName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int CompanyId { get; set; }
    }

    public class UpdateFinancialPeriodDto : CreateFinancialPeriodDto
    {
        public PeriodStatus PeriodStatus { get; set; }
    }

    public class CreateClosingEntryDto
    {
        public int PeriodId { get; set; }
        public DateTime ClosingDate { get; set; }
        public int ClosingJournalId { get; set; }
        public ClosingType ClosingType { get; set; }
    }

    public class UpdateClosingEntryDto : CreateClosingEntryDto
    {
    }

    public class ClosingEntryDto
    {
        public int Id { get; set; }
        public int PeriodId { get; set; }
        public DateTime ClosingDate { get; set; }
        public int ClosingJournalId { get; set; }
        public ClosingType ClosingType { get; set; }
    }

    public class IntercompanySettlementDto
    {
        public int Id { get; set; }
        public string SettlementNumber { get; set; } = string.Empty;
        public int FromCompanyId { get; set; }
        public int ToCompanyId { get; set; }
        public DateTime SettlementDate { get; set; }
        public decimal SettlementAmount { get; set; }
        public SettlementType SettlementType { get; set; }
        public string? Description { get; set; }
        public SettlementStatus SettlementStatus { get; set; }
        public int? JournalId { get; set; }
    }

    public class CreateIntercompanySettlementDto
    {
        public string SettlementNumber { get; set; } = string.Empty;
        public int FromCompanyId { get; set; }
        public int ToCompanyId { get; set; }
        public DateTime SettlementDate { get; set; }
        public decimal SettlementAmount { get; set; }
        public SettlementType SettlementType { get; set; }
        public string? Description { get; set; }
        public int? JournalId { get; set; }
    }

    public class UpdateIntercompanySettlementDto : CreateIntercompanySettlementDto
    {
        public SettlementStatus SettlementStatus { get; set; }
    }

    public class EntryRelationshipDto
    {
        public int Id { get; set; }
        public int SourceJournalId { get; set; }
        public int SourceEntryDetailId { get; set; }
        public int TargetJournalId { get; set; }
        public int TargetEntryDetailId { get; set; }
        public RelationshipType RelationshipType { get; set; }
        public string? Description { get; set; }
    }

    public class InvoiceTaxDto
    {
        public int Id { get; set; }
        public int? InvoiceId { get; set; }
        public int? IntercompanyInvoiceId { get; set; }
        public int TaxRateId { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal TaxAmount { get; set; }
    }
}
