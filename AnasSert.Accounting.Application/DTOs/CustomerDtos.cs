using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class CustomerDto
    {
        public int Id { get; set; }
        public string CustomerCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerNameAR { get; set; } = string.Empty;
        public CustomerType CustomerType { get; set; }
        public string? TaxNumber { get; set; }
        public string? City { get; set; }
        public string? Phone { get; set; }
        public int CompanyId { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal CurrentBalance { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateCustomerDto
    {
        public string CustomerCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerNameAR { get; set; } = string.Empty;
        public CustomerType CustomerType { get; set; }
        public string? TaxNumber { get; set; }
        public string? City { get; set; }
        public string? Phone { get; set; }
        public int CompanyId { get; set; }
        public decimal CreditLimit { get; set; }
    }

    public class UpdateCustomerDto : CreateCustomerDto
    {
        public bool IsActive { get; set; }
    }
}
