using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum BankIntegrationType
    {
        Manual,
        API,
        FileImport,
        ScreenScraping
    }

    public enum IntegrationStatus
    {
        Inactive,
        Active,
        Suspended,
        Failed
    }

    public class BankIntegration : BaseEntity
    {
        public int BankAccountId { get; set; }
        public BankAccount? BankAccount { get; set; }

        public string BankCode { get; set; } = string.Empty; // SWIFT code or internal bank code
        public string BankName { get; set; } = string.Empty;
        public BankIntegrationType IntegrationType { get; set; }

        public string APIEndpoint { get; set; } = string.Empty;
        public string APIKey { get; set; } = string.Empty;
        public string APISecret { get; set; } = string.Empty;
        public string? AccessToken { get; set; }
        public DateTime? TokenExpiry { get; set; }

        public IntegrationStatus Status { get; set; } = IntegrationStatus.Inactive;
        public DateTime? LastSyncDate { get; set; }
        public string? SyncStatus { get; set; } // Success, Failed, Partial

        public int SyncFrequencyHours { get; set; } = 24; // How often to sync
        public DateTime? NextSyncDate { get; set; }

        public bool AutoReconcile { get; set; } = false;
        public decimal AutoReconcileThreshold { get; set; } = 0.01m; // Amount tolerance for auto-matching

        public string? Configuration { get; set; } // JSON configuration for specific bank requirements
        public string? LastError { get; set; }
        public DateTime? LastErrorDate { get; set; }

        // Audit fields
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        // Calculated properties
        public bool IsActive => Status == IntegrationStatus.Active;
        public bool NeedsSync => NextSyncDate <= DateTime.UtcNow;
        public bool HasErrors => !string.IsNullOrEmpty(LastError) && LastErrorDate.HasValue &&
                                (DateTime.UtcNow - LastErrorDate.Value).TotalHours < 24;

        // Navigation properties
        public ICollection<BankIntegrationLog> Logs { get; set; } = new List<BankIntegrationLog>();
        public ICollection<BankStatementImport> Imports { get; set; } = new List<BankStatementImport>();
    }

    public class BankIntegrationLog : BaseEntity
    {
        public int BankIntegrationId { get; set; }
        public BankIntegration? Integration { get; set; }

        public string Action { get; set; } = string.Empty; // Sync, Import, Reconcile, etc.
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? ErrorDetails { get; set; }

        public int? RecordsProcessed { get; set; }
        public int? RecordsSuccessful { get; set; }
        public int? RecordsFailed { get; set; }

        public string? RequestData { get; set; } // For debugging
        public string? ResponseData { get; set; }
    }

    public class BankApiConfiguration : BaseEntity
    {
        public string BankCode { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;

        public string BaseUrl { get; set; } = string.Empty;
        public string AuthEndpoint { get; set; } = string.Empty;
        public string AccountsEndpoint { get; set; } = string.Empty;
        public string TransactionsEndpoint { get; set; } = string.Empty;

        public string AuthType { get; set; } = "OAuth2"; // OAuth2, APIKey, Basic
        public string ContentType { get; set; } = "application/json";

        public string? RequestTemplate { get; set; } // JSON template for requests
        public string? ResponseMapping { get; set; } // JSON mapping for responses

        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}




