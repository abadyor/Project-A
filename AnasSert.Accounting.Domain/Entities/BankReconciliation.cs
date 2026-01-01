using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum ReconciliationStatus
    {
        Open,
        InProgress,
        Reconciled,
        Disputed,
        Cancelled
    }

    public enum BankStatementFormat
    {
        CSV,
        Excel,
        OFX,
        QIF,
        PDF
    }

    public class BankReconciliation : BaseEntity
    {
        public int BankAccountId { get; set; }
        public BankAccount? BankAccount { get; set; }

        public DateTime StatementDate { get; set; }
        public decimal StatementBalance { get; set; }
        public decimal BookBalance { get; set; }
        public decimal Difference => StatementBalance - BookBalance;

        public ReconciliationStatus Status { get; set; } = ReconciliationStatus.Open;
        public DateTime? ReconciledDate { get; set; }
        public string? ReconciledBy { get; set; }

        public string? Notes { get; set; }

        // Calculated properties
        public bool IsBalanced => Math.Abs(Difference) < 0.01m; // Within 1 cent
        public decimal AbsoluteDifference => Math.Abs(Difference);

        // Navigation properties
        public ICollection<BankReconciliationItem> Items { get; set; } = new List<BankReconciliationItem>();
    }

    public class BankReconciliationItem : BaseEntity
    {
        public int BankReconciliationId { get; set; }
        public BankReconciliation? Reconciliation { get; set; }

        public DateTime TransactionDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }

        public bool IsCleared { get; set; } = false;
        public DateTime? ClearedDate { get; set; }

        // Reference to system transaction
        public int? SystemTransactionId { get; set; }
        public string? SystemTransactionType { get; set; } // Deposit, Withdrawal, Transfer, etc.

        // Manual matching
        public string? ReferenceNumber { get; set; }
        public string? Notes { get; set; }
    }

    public class BankStatementImport : BaseEntity
    {
        public int BankAccountId { get; set; }
        public BankAccount? BankAccount { get; set; }

        public string FileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public BankStatementFormat FileType { get; set; }

        public DateTime ImportDate { get; set; } = DateTime.UtcNow;
        public int RecordsImported { get; set; } = 0;
        public int RecordsMatched { get; set; } = 0;
        public int RecordsUnmatched { get; set; } = 0;

        public decimal TotalDebits { get; set; } = 0;
        public decimal TotalCredits { get; set; } = 0;
        public decimal NetAmount => TotalCredits - TotalDebits;

        public string Status { get; set; } = "Processing"; // Processing, Completed, Failed
        public string? ErrorMessage { get; set; }

        public string? ImportedBy { get; set; }

        // Navigation properties
        public ICollection<BankStatementTransaction> Transactions { get; set; } = new List<BankStatementTransaction>();
    }

    public class BankStatementTransaction : BaseEntity
    {
        public int BankStatementImportId { get; set; }
        public BankStatementImport? Import { get; set; }

        public DateTime TransactionDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string TransactionType { get; set; } = string.Empty; // Debit, Credit

        public string? ReferenceNumber { get; set; }
        public string? CheckNumber { get; set; }
        public decimal RunningBalance { get; set; }

        public bool IsMatched { get; set; } = false;
        public int? MatchedTransactionId { get; set; }
        public string? MatchStatus { get; set; } // Auto, Manual, Unmatched

        public string? Notes { get; set; }
    }
}




