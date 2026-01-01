using System;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class CompanyDto
    {
        public int Id { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string CompanyNameAR { get; set; } = string.Empty;
        public string? CompanyNameEN { get; set; }
        public string TaxNumber { get; set; } = string.Empty;
        public string? CommercialRegister { get; set; }
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string CurrencyCode { get; set; } = "LYD";
        public DateTime FiscalYearStart { get; set; }
        public CompanyType Type { get; set; }
        public int? ParentCompanyId { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateCompanyDto
    {
        public string CompanyName { get; set; } = string.Empty;
        public string CompanyNameAR { get; set; } = string.Empty;
        public string? CompanyNameEN { get; set; }
        public string TaxNumber { get; set; } = string.Empty;
        public string? CommercialRegister { get; set; }
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string CurrencyCode { get; set; } = "LYD";
        public DateTime FiscalYearStart { get; set; }
        public CompanyType Type { get; set; }
        public int? ParentCompanyId { get; set; }
    }

    public class UpdateCompanyDto : CreateCompanyDto
    {
        public bool IsActive { get; set; }
    }
}
