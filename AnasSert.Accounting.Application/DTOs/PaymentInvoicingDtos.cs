using System;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class IntercompanyInvoiceDto
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public int FromCompanyId { get; set; }
        public int ToCompanyId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Description { get; set; }
        public IntercompanyInvoiceStatus InvoiceStatus { get; set; }
        public int? JournalId { get; set; }
        public int? ProjectId { get; set; }
    }

    public class CreateIntercompanyInvoiceDto
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        public int FromCompanyId { get; set; }
        public int ToCompanyId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Description { get; set; }
        public int? ProjectId { get; set; }
    }

    public class UpdateIntercompanyInvoiceDto : CreateIntercompanyInvoiceDto
    {
        public IntercompanyInvoiceStatus InvoiceStatus { get; set; }
    }

}
