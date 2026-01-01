using System;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum RelationshipType
    {
        Reversal,
        Correction,
        Allocation,
        Settlement,
        Transfer
    }

    public class EntryRelationship : BaseEntity
    {
        public int SourceJournalId { get; set; }
        public GeneralJournal? SourceJournal { get; set; }
        
        public int SourceEntryDetailId { get; set; }
        public EntryDetail? SourceEntryDetail { get; set; }
        
        public int TargetJournalId { get; set; }
        public GeneralJournal? TargetJournal { get; set; }
        
        public int TargetEntryDetailId { get; set; }
        public EntryDetail? TargetEntryDetail { get; set; }
        
        public RelationshipType RelationshipType { get; set; }
        public string? Description { get; set; }
    }
}
