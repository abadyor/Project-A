using System;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum TaxType
    {
        VAT,
        IncomeTax,
        Withholding,
        StampDuty,
        Customs,
        LocalTax
    }

    public class TaxRate : BaseEntity
    {
        public string TaxCode { get; set; } = string.Empty;
        public string TaxNameAR { get; set; } = string.Empty;
        public string? TaxNameEN { get; set; }
        public decimal TaxRateValue { get; set; }
        public TaxType TaxType { get; set; }
        public DateTime EffectiveDate { get; set; }
        public bool IsActive { get; set; } = true;
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
    }

    public class InvoiceTax : BaseEntity
    {
        public int? InvoiceId { get; set; }
        public CustomerInvoice? Invoice { get; set; }
        
        public int? SupplierInvoiceId { get; set; }
        public SupplierInvoice? SupplierInvoice { get; set; }
        
        public int? IntercompanyInvoiceId { get; set; }
        public IntercompanyInvoice? IntercompanyInvoice { get; set; }
        
        public int TaxRateId { get; set; }
        public TaxRate? TaxRate { get; set; }
        
        public decimal TaxableAmount { get; set; }
        public decimal TaxAmount { get; set; }
    }
}
