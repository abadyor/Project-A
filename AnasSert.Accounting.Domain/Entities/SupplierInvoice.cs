using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum SupplierInvoiceStatus
    {
        Draft,
        Received,
        PartiallyPaid,
        Paid,
        Overdue,
        Cancelled
    }

    public enum SupplierInvoiceType
    {
        Purchase,
        Service,
        Contract,
        Expense
    }

    public class SupplierInvoice : BaseEntity
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        public int SupplierId { get; set; }
        public Supplier? Supplier { get; set; }
        
        public int? ProjectId { get; set; }
        public Project? Project { get; set; }
        
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; } = 0;
        public decimal DiscountAmount { get; set; } = 0;
        public decimal NetAmount { get; set; }
        public decimal PaidAmount { get; set; } = 0;
        public decimal BalanceAmount { get; set; }
        
        public SupplierInvoiceStatus Status { get; set; }
        public SupplierInvoiceType Type { get; set; }
        
        public string? PaymentTerms { get; set; }
        
        public int? JournalId { get; set; }
        public GeneralJournal? Journal { get; set; }
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        
        public ICollection<InvoiceTax> InvoiceTaxes { get; set; } = new List<InvoiceTax>();
    }
}









