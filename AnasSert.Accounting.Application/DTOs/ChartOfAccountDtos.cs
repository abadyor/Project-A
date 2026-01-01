using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class ChartOfAccountDto
    {
        public int Id { get; set; }
        public string AccountCode { get; set; } = string.Empty;
        public string AccountNameAR { get; set; } = string.Empty;
        public string? AccountNameEN { get; set; }
        public string AccountName => AccountNameEN ?? AccountNameAR;
        public AccountType Type { get; set; }
        public AccountNature AccountNature { get; set; }
        public int? ParentAccountId { get; set; }
        public int CompanyId { get; set; }
        public int Level { get; set; }
        public bool IsActive { get; set; }
        public bool Taxable { get; set; }
        public decimal CurrentBalance { get; set; }
    }

    public class CreateChartOfAccountDto
    {
        public string AccountCode { get; set; } = string.Empty;
        public string AccountNameAR { get; set; } = string.Empty;
        public string? AccountNameEN { get; set; }
        public AccountType Type { get; set; }
        public AccountNature AccountNature { get; set; }
        public int? ParentAccountId { get; set; }
        public int CompanyId { get; set; }
        public bool Taxable { get; set; }
    }

    public class UpdateChartOfAccountDto : CreateChartOfAccountDto
    {
        public bool IsActive { get; set; }
    }
}
