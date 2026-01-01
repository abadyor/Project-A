using System;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum IntercompanyInvoiceStatus
    {
        Draft,
        Sent,
        Approved,
        Paid,
        Rejected
    }

    public class IntercompanyInvoice : BaseEntity
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        
        public int FromCompanyId { get; set; }
        public Company? FromCompany { get; set; }
        
        public int ToCompanyId { get; set; }
        public Company? ToCompany { get; set; }
        
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Description { get; set; }
        
        public IntercompanyInvoiceStatus InvoiceStatus { get; set; }
        
        public int? JournalId { get; set; }
        public GeneralJournal? Journal { get; set; }
        
        public int? ProjectId { get; set; }
        public Project? Project { get; set; }
    }
}
