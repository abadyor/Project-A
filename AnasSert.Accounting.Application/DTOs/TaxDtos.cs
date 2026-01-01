using System;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    // TaxRate DTOs
    public class TaxRateDto
    {
        public int Id { get; set; }
        public string TaxCode { get; set; } = string.Empty;
        public string TaxNameAR { get; set; } = string.Empty;
        public string? TaxNameEN { get; set; }
        public decimal TaxRateValue { get; set; }
        public int TaxType { get; set; }
        public string TaxTypeName { get; set; } = string.Empty;
        public DateTime EffectiveDate { get; set; }
        public bool IsActive { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreateTaxRateDto
    {
        public string TaxCode { get; set; } = string.Empty;
        public string TaxNameAR { get; set; } = string.Empty;
        public string? TaxNameEN { get; set; }
        public decimal TaxRateValue { get; set; }
        public int TaxType { get; set; }
        public DateTime EffectiveDate { get; set; }
        public int CompanyId { get; set; }
    }

    public class UpdateTaxRateDto
    {
        public string TaxCode { get; set; } = string.Empty;
        public string TaxNameAR { get; set; } = string.Empty;
        public string? TaxNameEN { get; set; }
        public decimal TaxRateValue { get; set; }
        public int TaxType { get; set; }
        public DateTime EffectiveDate { get; set; }
        public bool IsActive { get; set; }
        public int CompanyId { get; set; }
    }

    // InvoiceTax DTOs
    public class InvoiceTaxDto
    {
        public int Id { get; set; }
        public int? InvoiceId { get; set; }
        public string? InvoiceNumber { get; set; }
        public int? SupplierInvoiceId { get; set; }
        public string? SupplierInvoiceNumber { get; set; }
        public int? IntercompanyInvoiceId { get; set; }
        public string? IntercompanyInvoiceNumber { get; set; }
        public int TaxRateId { get; set; }
        public string TaxRateName { get; set; } = string.Empty;
        public decimal TaxRateValue { get; set; }
        public decimal TaxableAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreateInvoiceTaxDto
    {
        public int? InvoiceId { get; set; }
        public int? SupplierInvoiceId { get; set; }
        public int? IntercompanyInvoiceId { get; set; }
        public int TaxRateId { get; set; }
        public decimal TaxableAmount { get; set; }
    }

    public class UpdateInvoiceTaxDto
    {
        public decimal TaxableAmount { get; set; }
        public int TaxRateId { get; set; }
    }

    // Tax Summary DTOs
    public class TaxSummaryDto
    {
        public string TaxType { get; set; } = string.Empty;
        public decimal TotalTaxableAmount { get; set; }
        public decimal TotalTaxAmount { get; set; }
        public int TaxRatesCount { get; set; }
        public int InvoicesCount { get; set; }
    }
}