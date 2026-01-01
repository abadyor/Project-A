using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum BatchPaymentMethod
    {
        Cash,
        Check,
        BankTransfer,
        WireTransfer,
        EFT,
        CreditCard,
        DebitCard,
        OnlinePayment
    }

    public enum BatchStatus
    {
        Draft,
        PendingApproval,
        Approved,
        Processing,
        PartiallyProcessed,
        Completed,
        Failed,
        Cancelled
    }

    public enum PaymentPriority
    {
        Low,
        Normal,
        High,
        Urgent
    }

    public class PaymentBatch : BaseEntity
    {
        public string BatchNumber { get; set; } = string.Empty;
        public string BatchName { get; set; } = string.Empty;

        public DateTime BatchDate { get; set; } = DateTime.UtcNow;
        public BatchPaymentMethod PaymentMethod { get; set; }
        public PaymentPriority Priority { get; set; } = PaymentPriority.Normal;

        public int CompanyId { get; set; }
        public Company? Company { get; set; }

        public decimal TotalAmount { get; set; }
        public int TotalPayments { get; set; }

        public BatchStatus Status { get; set; } = BatchStatus.Draft;

        public string? CreatedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? ApprovedBy { get; set; }

        public string? ProcessedBy { get; set; }
        public DateTime? ProcessedDate { get; set; }

        public string? CancelledBy { get; set; }
        public DateTime? CancelledDate { get; set; }
        public string? CancellationReason { get; set; }

        public string? Notes { get; set; }

        // Bank information for EFT/Transfer
        public int? BankAccountId { get; set; }
        public BankAccount? BankAccount { get; set; }

        public string? BeneficiaryBankName { get; set; }
        public string? BeneficiaryAccountNumber { get; set; }
        public string? BeneficiaryAccountName { get; set; }

        // Processing details
        public int ProcessedPayments { get; set; } = 0;
        public int FailedPayments { get; set; } = 0;
        public decimal ProcessedAmount { get; set; } = 0;

        // Calculated properties
        public bool IsCompleted => Status == BatchStatus.Completed;
        public bool IsProcessing => Status == BatchStatus.Processing || Status == BatchStatus.PartiallyProcessed;
        public bool CanBeProcessed => Status == BatchStatus.Approved;
        public bool CanBeCancelled => Status == BatchStatus.Draft || Status == BatchStatus.PendingApproval;

        // Navigation properties
        public ICollection<PaymentOrder> Payments { get; set; } = new List<PaymentOrder>();
        public ICollection<PaymentBatchLog> Logs { get; set; } = new List<PaymentBatchLog>();
    }

    public class PaymentBatchLog : BaseEntity
    {
        public int PaymentBatchId { get; set; }
        public PaymentBatch? Batch { get; set; }

        public string Action { get; set; } = string.Empty; // Created, Approved, Processed, etc.
        public string Description { get; set; } = string.Empty;
        public string? UserId { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public string? OldStatus { get; set; }
        public string? NewStatus { get; set; }
        public string? AdditionalData { get; set; } // JSON for additional info
    }
}
