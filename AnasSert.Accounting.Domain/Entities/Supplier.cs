using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum SupplierType
    {
        Local,
        International,
        Government
    }

    public class Supplier : BaseEntity
    {
        public string SupplierCode { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public string SupplierNameAR { get; set; } = string.Empty;
        public SupplierType SupplierType { get; set; }
        public string? TaxNumber { get; set; }
        public string? TaxCardNumber { get; set; }
        public string? CommercialRegister { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        
        public int PaymentTerms { get; set; } = 30;
        public decimal CurrentBalance { get; set; } = 0;
        public string? BankDetails { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
