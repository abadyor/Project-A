namespace AnasSert.Accounting.Application.DTOs
{
    public class CurrencyDto
    {
        public int Id { get; set; }
        public string CurrencyCode { get; set; } = string.Empty;
        public string CurrencyName { get; set; } = string.Empty;
        public string? CurrencySymbol { get; set; }
        public decimal ExchangeRate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateCurrencyDto
    {
        public string CurrencyCode { get; set; } = string.Empty;
        public string CurrencyName { get; set; } = string.Empty;
        public string? CurrencySymbol { get; set; }
        public decimal ExchangeRate { get; set; } = 1.0m;
        public bool IsActive { get; set; } = true;
    }

    public class UpdateCurrencyDto
    {
        public string CurrencyCode { get; set; } = string.Empty;
        public string CurrencyName { get; set; } = string.Empty;
        public string? CurrencySymbol { get; set; }
        public decimal ExchangeRate { get; set; }
        public bool IsActive { get; set; }
    }
}
