using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class CustomerInvoiceDto
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int? ProjectId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceAmount { get; set; }
        public InvoiceStatus Status { get; set; }
        public InvoiceType Type { get; set; }
    }

    public class CreateCustomerInvoiceDto
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public int? ProjectId { get; set; }
        public int CompanyId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal TotalAmount { get; set; }
        public InvoiceType Type { get; set; }
        public string? PaymentTerms { get; set; }
    }

    public class UpdateCustomerInvoiceDto : CreateCustomerInvoiceDto
    {
        public InvoiceStatus Status { get; set; }
    }
}
