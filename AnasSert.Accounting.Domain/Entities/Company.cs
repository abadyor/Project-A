using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum CompanyType
    {
        Holding,
        Subsidiary,
        Branch
    }

    public class Company : BaseEntity
    {
        public string CompanyName { get; set; } = string.Empty;
        public string CompanyNameAR { get; set; } = string.Empty;
        public string? CompanyNameEN { get; set; }
        public string TaxNumber { get; set; } = string.Empty;
        public string? CommercialRegister { get; set; }
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        
        public CompanyType Type { get; set; } = CompanyType.Subsidiary;
        public string CurrencyCode { get; set; } = "LYD";
        public DateTime FiscalYearStart { get; set; } = new DateTime(2024, 1, 1);
        public bool IsActive { get; set; } = true;

        public int? ParentCompanyId { get; set; }
        public Company? ParentCompany { get; set; }
        public ICollection<Company> Subsidiaries { get; set; } = new List<Company>();
        
        // Navigation properties
        public ICollection<Project> Projects { get; set; } = new List<Project>();
        public ICollection<ChartOfAccount> Accounts { get; set; } = new List<ChartOfAccount>();
        public ICollection<Customer> Customers { get; set; } = new List<Customer>();
        public ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();
    }
}
