using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum JournalType
    {
        General,
        Opening,
        Closing,
        Adjustment,
        Reversal,
        Transfer
    }

    public enum JournalStatus
    {
        Draft = 0,
        Submitted = 1,
        Approved = 2,
        Posted = 3,
        Rejected = 4,
        Cancelled = 5
    }

    public class GeneralJournal : BaseEntity
    {
        public string JournalNumber { get; set; } = string.Empty;
        public DateTime JournalDate { get; set; }
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        public string? Description { get; set; }
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public JournalType Type { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? ReferenceType { get; set; }

        public JournalStatus Status { get; set; } = JournalStatus.Draft;
        
        // Persisted to database
        public bool Posted { get; set; } = false;
        
        public string? PostedBy { get; set; }
        public DateTime? PostedDate { get; set; }
        public string? SubmittedBy { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public ICollection<EntryDetail> EntryDetails { get; set; } = new List<EntryDetail>();
    }
}
