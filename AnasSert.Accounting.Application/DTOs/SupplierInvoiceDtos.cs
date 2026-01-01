using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class SupplierInvoiceDto
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public int? ProjectId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceAmount { get; set; }
        public SupplierInvoiceStatus Status { get; set; }
        public SupplierInvoiceType Type { get; set; }
        public string? PaymentTerms { get; set; }
        public int? JournalId { get; set; }
        public int CompanyId { get; set; }
    }

    public class CreateSupplierInvoiceDto
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        public int SupplierId { get; set; }
        public int? ProjectId { get; set; }
        public int CompanyId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal TotalAmount { get; set; }
        public SupplierInvoiceType Type { get; set; }
        public string? PaymentTerms { get; set; }
    }

    public class UpdateSupplierInvoiceDto : CreateSupplierInvoiceDto { }
}
