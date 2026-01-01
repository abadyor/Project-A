using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum PaymentMethod
    {
        Cash,
        Check,
        BankTransfer,
        CreditCard,
        LetterOfCredit
    }

    public enum PaymentStatus
    {
        Draft,
        PendingApproval,
        Approved,
        Rejected,
        Paid,
        Cancelled
    }

    public class PaymentOrder : BaseEntity
    {
        public string OrderNumber { get; set; } = string.Empty;
        
        public int? SupplierId { get; set; }
        public Supplier? Supplier { get; set; }
        
        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        
        public DateTime PaymentDate { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string? BankAccount { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Description { get; set; }
        
        public PaymentStatus PaymentStatus { get; set; }
        
        public int? PaymentBatchId { get; set; }
        public PaymentBatch? PaymentBatch { get; set; }
        
        public int? JournalId { get; set; }
        public GeneralJournal? Journal { get; set; }
        
        public ICollection<ApprovalChain> ApprovalChains { get; set; } = new List<ApprovalChain>();
    }
}
