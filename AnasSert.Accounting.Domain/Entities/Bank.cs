using System;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum BankAccountType
    {
        Current,
        Savings,
        Investment,
        LetterOfCredit
    }

    public enum BankAccountStatus
    {
        Active = 0,
        Inactive = 1,
        Closed = 2,
        Frozen = 3,
        Suspended = 4
    }

    public class BankAccount : BaseEntity
    {
        public string AccountNumber { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string BankNameAR { get; set; } = string.Empty;
        public string? BranchName { get; set; }
        public BankAccountType AccountType { get; set; }
        public string CurrencyCode { get; set; } = "LYD";
        
        public decimal OpeningBalance { get; set; } = 0;
        public decimal CurrentBalance { get; set; } = 0;
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        public BankAccountStatus Status { get; set; } = BankAccountStatus.Active;
        public bool IsActive => Status == BankAccountStatus.Active;
        public ICollection<BankStatement> Statements { get; set; } = new List<BankStatement>();
    }

    public class BankStatement : BaseEntity
    {
        public int BankAccountId { get; set; }
        public BankAccount? BankAccount { get; set; }
        
        public DateTime StatementDate { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal ClosingBalance { get; set; }
        public string? StatementFile { get; set; }
        
        public bool IsReconciled { get; set; } = false;
        public int? ReconciledBy { get; set; }
        public DateTime? ReconciledDate { get; set; }
    }
}
