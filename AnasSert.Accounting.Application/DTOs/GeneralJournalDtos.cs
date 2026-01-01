using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class GeneralJournalDto
    {
        public int Id { get; set; }
        public string JournalNumber { get; set; } = string.Empty;
        public DateTime JournalDate { get; set; }
        public int CompanyId { get; set; }
        public string? Description { get; set; }
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public JournalType Type { get; set; }
        public string? ReferenceNumber { get; set; }
        public JournalStatus Status { get; set; } = JournalStatus.Draft;
        public bool Posted => Status == JournalStatus.Posted;
        public string? PostedBy { get; set; }
        public DateTime? PostedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTime? LastModifiedAt { get; set; }
        public List<EntryDetailDto> EntryDetails { get; set; } = new();
    }


    public class EntryDetailDto
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public string AccountName { get; set; } = string.Empty;
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public string? Description { get; set; }
        public int? ProjectId { get; set; }
        public int? CostCenterId { get; set; }
    }

    public class CreateGeneralJournalDto
    {
        public string JournalNumber { get; set; } = string.Empty;
        public DateTime JournalDate { get; set; }
        public int CompanyId { get; set; }
        public string? Description { get; set; }
        public JournalType Type { get; set; }
        public string? ReferenceNumber { get; set; }
        public List<CreateEntryDetailDto> EntryDetails { get; set; } = new();
    }

    public class CreateEntryDetailDto
    {
        public int AccountId { get; set; }
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public string? Description { get; set; }
        public int? ProjectId { get; set; }
        public int? CostCenterId { get; set; }
    }

    public class UpdateGeneralJournalDto : CreateGeneralJournalDto { }

    // DTO لتسجيل المدفوعات
    public class PaymentRecordDto
    {
        public decimal PaymentAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? PaymentMethod { get; set; }
        public string? Reference { get; set; }
        public string? Notes { get; set; }
    }
}
