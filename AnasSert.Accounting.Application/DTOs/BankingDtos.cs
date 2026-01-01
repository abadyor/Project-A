using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    // Bank Reconciliation DTOs
    public class BankReconciliationDto
    {
        public int Id { get; set; }
        public int BankAccountId { get; set; }
        public string? BankAccountName { get; set; }
        public DateTime StatementDate { get; set; }
        public decimal StatementBalance { get; set; }
        public decimal BookBalance { get; set; }
        public decimal Difference { get; set; }
        public ReconciliationStatus Status { get; set; } = ReconciliationStatus.Open;
        public DateTime? ReconciledDate { get; set; }
        public string? ReconciledBy { get; set; }
        public string? Notes { get; set; }
        public bool IsBalanced { get; set; }
        public decimal AbsoluteDifference { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreateBankReconciliationDto
    {
        public int BankAccountId { get; set; }
        public DateTime StatementDate { get; set; }
        public decimal StatementBalance { get; set; }
        public decimal BookBalance { get; set; }
        public string? Notes { get; set; }
    }

    public class UpdateBankReconciliationDto
    {
        public ReconciliationStatus? Status { get; set; }
        public DateTime? ReconciledDate { get; set; }
        public string? Notes { get; set; }
    }

    public class AutoMatchResultDto
    {
        public int ReconciliationId { get; set; }
        public int MatchedTransactions { get; set; }
        public int UnmatchedTransactions { get; set; }
        public int DiscrepanciesFound { get; set; }
        public decimal TotalMatchedAmount { get; set; }
        public string MatchStatus { get; set; } = string.Empty;
        public DateTime ProcessedAt { get; set; }
    }

    public class AutoMatchCriteriaDto
    {
        public decimal AmountTolerance { get; set; } = 0.01m;
        public int DateToleranceDays { get; set; } = 3;
        public bool MatchByReference { get; set; } = true;
        public bool MatchByAmount { get; set; } = true;
        public bool MatchByDescription { get; set; } = false;
    }

    // Payment Batch DTOs
    public class PaymentBatchDto
    {
        public int Id { get; set; }
        public string BatchNumber { get; set; } = string.Empty;
        public string BatchName { get; set; } = string.Empty;
        public DateTime BatchDate { get; set; } = DateTime.UtcNow;
        public BatchPaymentMethod PaymentMethod { get; set; }
        public PaymentPriority Priority { get; set; } = PaymentPriority.Normal;
        public int CompanyId { get; set; }
        public string? CompanyName { get; set; }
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
        public int? BankAccountId { get; set; }
        public string? BankAccountName { get; set; }
        public string? BeneficiaryBankName { get; set; }
        public string? BeneficiaryAccountNumber { get; set; }
        public string? BeneficiaryAccountName { get; set; }
        public int ProcessedPayments { get; set; } = 0;
        public int FailedPayments { get; set; } = 0;
        public decimal ProcessedAmount { get; set; } = 0;
        public bool IsCompleted { get; set; }
        public bool IsProcessing { get; set; }
        public bool CanBeProcessed { get; set; }
        public bool CanBeCancelled { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreatePaymentBatchDto
    {
        public string BatchNumber { get; set; } = string.Empty;
        public string BatchName { get; set; } = string.Empty;
        public DateTime BatchDate { get; set; } = DateTime.UtcNow;
        public BatchPaymentMethod PaymentMethod { get; set; }
        public PaymentPriority Priority { get; set; } = PaymentPriority.Normal;
        public int CompanyId { get; set; }
        public decimal TotalAmount { get; set; }
        public int TotalPayments { get; set; }
        public int? BankAccountId { get; set; }
        public string? BeneficiaryBankName { get; set; }
        public string? BeneficiaryAccountNumber { get; set; }
        public string? BeneficiaryAccountName { get; set; }
        public string? Notes { get; set; }
    }

    public class UpdatePaymentBatchDto
    {
        public BatchStatus? Status { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime? ProcessedDate { get; set; }
        public string? CancellationReason { get; set; }
        public decimal? ProcessedAmount { get; set; }
        public int? FailedPayments { get; set; }
    }

    public class CompleteBatchDto
    {
        public decimal ProcessedAmount { get; set; }
        public int FailedPayments { get; set; }
    }

    public class AddPaymentToBatchDto
    {
        public int PaymentOrderId { get; set; }
        public decimal Amount { get; set; }
        public string Reference { get; set; } = string.Empty;
    }

    // Bank Integration DTOs
    public class BankIntegrationDto
    {
        public int Id { get; set; }
        public int BankAccountId { get; set; }
        public string? BankAccountName { get; set; }
        public string BankCode { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public BankIntegrationType IntegrationType { get; set; }
        public string APIEndpoint { get; set; } = string.Empty;
        public IntegrationStatus Status { get; set; } = IntegrationStatus.Inactive;
        public DateTime? LastSyncDate { get; set; }
        public string? SyncStatus { get; set; }
        public int SyncFrequencyHours { get; set; } = 24;
        public DateTime? NextSyncDate { get; set; }
        public bool AutoReconcile { get; set; } = false;
        public decimal AutoReconcileThreshold { get; set; } = 0.01m;
        public string? LastError { get; set; }
        public DateTime? LastErrorDate { get; set; }
        public bool IsActive { get; set; }
        public bool NeedsSync { get; set; }
        public bool HasErrors { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreateBankIntegrationDto
    {
        public int BankAccountId { get; set; }
        public string BankCode { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public BankIntegrationType IntegrationType { get; set; }
        public string APIEndpoint { get; set; } = string.Empty;
        public string APIKey { get; set; } = string.Empty;
        public string APISecret { get; set; } = string.Empty;
        public int SyncFrequencyHours { get; set; } = 24;
        public bool AutoReconcile { get; set; } = false;
        public decimal AutoReconcileThreshold { get; set; } = 0.01m;
    }

    public class UpdateBankIntegrationDto
    {
        public string? APIEndpoint { get; set; }
        public string? APIKey { get; set; }
        public string? APISecret { get; set; }
        public IntegrationStatus? Status { get; set; }
        public int? SyncFrequencyHours { get; set; }
        public bool? AutoReconcile { get; set; }
        public decimal? AutoReconcileThreshold { get; set; }
    }

    // Sync and Connection DTOs
    public class SyncResultDto
    {
        public int IntegrationId { get; set; }
        public bool Success { get; set; }
        public int TransactionsImported { get; set; }
        public DateTime LastSyncDate { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? ErrorDetails { get; set; }
    }

    public class ConnectionTestResultDto
    {
        public int IntegrationId { get; set; }
        public bool ConnectionSuccessful { get; set; }
        public int ResponseTime { get; set; } // milliseconds
        public string Message { get; set; } = string.Empty;
        public string? ErrorDetails { get; set; }
        public DateTime TestTime { get; set; }
    }

    // Bank Statement Import DTOs
    public class BankStatementImportDto
    {
        public int Id { get; set; }
        public int BankAccountId { get; set; }
        public string? BankAccountName { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public BankStatementFormat FileType { get; set; }
        public DateTime ImportDate { get; set; } = DateTime.UtcNow;
        public int RecordsImported { get; set; } = 0;
        public int RecordsMatched { get; set; } = 0;
        public int RecordsUnmatched { get; set; } = 0;
        public decimal TotalDebits { get; set; } = 0;
        public decimal TotalCredits { get; set; } = 0;
        public decimal NetAmount { get; set; }
        public string Status { get; set; } = "Processing";
        public string? ErrorMessage { get; set; }
        public string? ImportedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateBankStatementImportDto
    {
        public int BankAccountId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public BankStatementFormat FileType { get; set; }
    }

    public class UpdateBankStatementImportDto
    {
        public string? Status { get; set; }
        public string? ErrorMessage { get; set; }
    }

    // Bank Statement Transaction DTOs
    public class BankStatementTransactionDto
    {
        public int Id { get; set; }
        public int BankStatementImportId { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public string? Reference { get; set; }
        public bool IsMatched { get; set; } = false;
        public int? MatchedJournalEntryId { get; set; }
        public int? MatchedPaymentOrderId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateBankStatementTransactionDto
    {
        public int BankStatementImportId { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public string? Reference { get; set; }
    }

    public class UpdateBankStatementTransactionDto
    {
        public DateTime? TransactionDate { get; set; }
        public string? Description { get; set; }
        public decimal? Amount { get; set; }
        public string? TransactionType { get; set; }
        public string? Reference { get; set; }
        public bool? IsMatched { get; set; }
        public int? MatchedJournalEntryId { get; set; }
        public int? MatchedPaymentOrderId { get; set; }
    }

    // Payment Batch Log DTOs
    public class PaymentBatchLogDto
    {
        public int Id { get; set; }
        public int PaymentBatchId { get; set; }
        public DateTime LogDate { get; set; }
        public string Action { get; set; } = string.Empty;
        public string? Details { get; set; }
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreatePaymentBatchLogDto
    {
        public int PaymentBatchId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string? Details { get; set; }
    }

    public class UpdatePaymentBatchLogDto
    {
        public string? Action { get; set; }
        public string? Details { get; set; }
    }

    // Bank Integration Log DTOs
    public class BankIntegrationLogDto
    {
        public int Id { get; set; }
        public int BankIntegrationId { get; set; }
        public DateTime LogDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? Details { get; set; }
        public int RecordsProcessed { get; set; }
        public int RecordsAdded { get; set; }
        public int RecordsUpdated { get; set; }
        public int RecordsFailed { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateBankIntegrationLogDto
    {
        public int BankIntegrationId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? Details { get; set; }
        public int RecordsProcessed { get; set; }
        public int RecordsAdded { get; set; }
        public int RecordsUpdated { get; set; }
        public int RecordsFailed { get; set; }
    }

    public class UpdateBankIntegrationLogDto
    {
        public string? Status { get; set; }
        public string? Message { get; set; }
        public string? Details { get; set; }
        public int? RecordsProcessed { get; set; }
        public int? RecordsAdded { get; set; }
        public int? RecordsUpdated { get; set; }
        public int? RecordsFailed { get; set; }
    }

    // Bank API Configuration DTOs
    public class BankApiConfigurationDto
    {
        public int Id { get; set; }
        public int BankIntegrationId { get; set; }
        public string ConfigKey { get; set; } = string.Empty;
        public string ConfigValue { get; set; } = string.Empty;
        public bool IsSensitive { get; set; } = false;
        public DateTime? LastUpdated { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateBankApiConfigurationDto
    {
        public int BankIntegrationId { get; set; }
        public string ConfigKey { get; set; } = string.Empty;
        public string ConfigValue { get; set; } = string.Empty;
        public bool IsSensitive { get; set; } = false;
    }

    public class UpdateBankApiConfigurationDto
    {
        public string? ConfigKey { get; set; }
        public string? ConfigValue { get; set; }
        public bool? IsSensitive { get; set; }
    }
}
