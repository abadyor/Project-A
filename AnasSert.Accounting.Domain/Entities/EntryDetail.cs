using System;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public class EntryDetail : BaseEntity
    {
        public int JournalId { get; set; }
        public GeneralJournal? GeneralJournal { get; set; }
        
        public int AccountId { get; set; }
        public ChartOfAccount? Account { get; set; }
        
        public decimal DebitAmount { get; set; } = 0;
        public decimal CreditAmount { get; set; } = 0;
        public string? Description { get; set; }
        
        public int? CostCenterId { get; set; }
        public CostCenter? CostCenter { get; set; }
        
        public int? ProjectId { get; set; }
        public Project? Project { get; set; }
        
        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }
        
        public int? SupplierId { get; set; }
        public Supplier? Supplier { get; set; }
        
        public decimal TaxAmount { get; set; } = 0;
        public string? ReferenceNumber { get; set; }
    }
}
