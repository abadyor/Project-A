using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public class Currency : BaseEntity
    {
        public string CurrencyCode { get; set; } = string.Empty;
        public string CurrencyName { get; set; } = string.Empty;
        public string? CurrencySymbol { get; set; }
        public decimal ExchangeRate { get; set; } = 1.0m;
        public bool IsActive { get; set; } = true;
    }
}
