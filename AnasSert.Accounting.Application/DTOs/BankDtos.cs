using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class BankAccountDto
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string BankNameAR { get; set; } = string.Empty;
        public string? BranchName { get; set; }
        public BankAccountType AccountType { get; set; }
        public string CurrencyCode { get; set; } = "LYD";
        public decimal OpeningBalance { get; set; }
        public decimal CurrentBalance { get; set; }
        public int CompanyId { get; set; }
        public BankAccountStatus Status { get; set; }
        public bool IsActive { get; set; }
        public IReadOnlyList<BankStatementDto> StatementHistory { get; set; } = new List<BankStatementDto>();
    }

    public class CreateBankAccountDto
    {
        public string AccountNumber { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string BankNameAR { get; set; } = string.Empty;
        public string? BranchName { get; set; }
        public BankAccountType AccountType { get; set; }
        public string CurrencyCode { get; set; } = "LYD";
        public decimal OpeningBalance { get; set; }
        public int CompanyId { get; set; }
    }

    public class UpdateBankAccountDto
    {
        public string BankName { get; set; } = string.Empty;
        public string? BranchName { get; set; }
        public BankAccountType AccountType { get; set; }
    }

    public class BankStatementDto
    {
        public int Id { get; set; }
        public int BankAccountId { get; set; }
        public DateTime StatementDate { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal ClosingBalance { get; set; }
        public string? StatementFile { get; set; }
        public bool IsReconciled { get; set; }
        public int? ReconciledBy { get; set; }
        public DateTime? ReconciledDate { get; set; }
    }

    public class CreateBankStatementDto
    {
        public int BankAccountId { get; set; }
        public DateTime StatementDate { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal ClosingBalance { get; set; }
        public string? StatementFile { get; set; }
    }

    public class UpdateBankStatementDto
    {
        public DateTime StatementDate { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal ClosingBalance { get; set; }
        public string? StatementFile { get; set; }
        public bool IsReconciled { get; set; }
    }

    public class BankTransactionDto
    {
        public int Id { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? Reference { get; set; }
        public int? RelatedAccountId { get; set; }
    }
}