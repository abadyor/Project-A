using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum AccountType
    {
        Asset,
        Liability,
        Equity,
        Revenue,
        Expense
    }

    public enum AccountNature
    {
        Debit,
        Credit
    }

    public class ChartOfAccount : BaseEntity
    {
        public string AccountCode { get; set; } = string.Empty;
        public string AccountNameAR { get; set; } = string.Empty;
        public string? AccountNameEN { get; set; }

        [NotMapped]
        public string? NameAR 
        { 
            get => AccountNameAR; 
            set => AccountNameAR = value ?? string.Empty; 
        }

        
        public AccountType Type { get; set; }
        public AccountNature AccountNature { get; set; }
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        
        public int? ParentAccountId { get; set; }
        public ChartOfAccount? ParentAccount { get; set; }
        public ICollection<ChartOfAccount> SubAccounts { get; set; } = new List<ChartOfAccount>();
        
        public int Level { get; set; } = 1;
        public bool IsActive { get; set; } = true;
        public bool Taxable { get; set; } = false;
        public decimal CurrentBalance { get; set; } = 0;
    }
}
