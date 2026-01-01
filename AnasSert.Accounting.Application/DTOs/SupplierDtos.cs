using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class SupplierDto
    {
        public int Id { get; set; }
        public string SupplierCode { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public string SupplierNameAR { get; set; } = string.Empty;
        public SupplierType SupplierType { get; set; }
        public string? TaxNumber { get; set; }
        public int CompanyId { get; set; }
        public decimal CurrentBalance { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateSupplierDto
    {
        public string SupplierCode { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public string SupplierNameAR { get; set; } = string.Empty;
        public SupplierType SupplierType { get; set; }
        public string? TaxNumber { get; set; }
        public int CompanyId { get; set; }
    }

    public class UpdateSupplierDto : CreateSupplierDto
    {
        public bool IsActive { get; set; }
    }
}
