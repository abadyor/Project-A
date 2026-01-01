using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{

    public enum AuditSeverity
    {
        Low,
        Medium,
        High,
        Critical
    }

    public class AuditEntry : BaseEntity
    {
        public string TableName { get; set; } = string.Empty;
        public string RecordId { get; set; } = string.Empty;
        public AuditAction Action { get; set; }

        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public int? CompanyId { get; set; }
        public Company? Company { get; set; }

        public string? OldValues { get; set; } // JSON string
        public string? NewValues { get; set; } // JSON string
        public string? ChangedColumns { get; set; } // JSON array of changed column names

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string IPAddress { get; set; } = string.Empty;
        public string? UserAgent { get; set; }
        public string? SessionId { get; set; }
        public string? TransactionId { get; set; }
        public string? CorrelationId { get; set; }

        // Additional context
        public string? Module { get; set; } // Accounting, HR, Inventory, etc.
        public string? SubModule { get; set; } // More specific module
        public string? ActionDetails { get; set; } // Additional action details

        public AuditSeverity Severity { get; set; } = AuditSeverity.Low;
        public bool IsSensitive { get; set; } = false;

        // For compliance and retention
        public bool IsArchived { get; set; } = false;
        public DateTime? RetentionDate { get; set; }

        // Calculated properties
        public bool HasChanges => !string.IsNullOrEmpty(ChangedColumns);
        public bool IsSystemAction => string.IsNullOrEmpty(UserId);
        public string ActionDescription => $"{Action} on {TableName} (ID: {RecordId})";
    }

    public class AuditConfiguration : BaseEntity
    {
        public string TableName { get; set; } = string.Empty;
        public bool IsAudited { get; set; } = true;
        public AuditSeverity DefaultSeverity { get; set; } = AuditSeverity.Low;

        public ICollection<string> SensitiveColumns { get; set; } = new List<string>();
        public ICollection<string> ExcludedColumns { get; set; } = new List<string>();

        public bool AuditReads { get; set; } = false; // Usually disabled for performance
        public bool AuditDeletes { get; set; } = true;
        public bool AuditUpdates { get; set; } = true;
        public bool AuditCreates { get; set; } = true;

        public int RetentionDays { get; set; } = 2555; // 7 years default
        public bool IsActive { get; set; } = true;
    }

    public class AuditReport : BaseEntity
    {
        public string ReportName { get; set; } = string.Empty;
        public string ReportNameAR { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public string Query { get; set; } = string.Empty; // SQL query or stored procedure
        public string Parameters { get; set; } = string.Empty; // JSON parameters definition

        public int CreatedById { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public bool IsPublic { get; set; } = false;
        public bool IsActive { get; set; } = true;

        public string? Schedule { get; set; } // Cron expression for scheduled reports
        public string? Recipients { get; set; } // Email recipients for scheduled reports

        // Navigation properties
        public ICollection<AuditReportExecution> Executions { get; set; } = new List<AuditReportExecution>();
    }

    public class AuditReportExecution : BaseEntity
    {
        public int AuditReportId { get; set; }
        public AuditReport? Report { get; set; }

        public DateTime ExecutedDate { get; set; } = DateTime.UtcNow;
        public string ExecutedBy { get; set; } = string.Empty;

        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }

        public int RecordsReturned { get; set; }
        public string? ParametersUsed { get; set; } // JSON of parameters used

        public string? FilePath { get; set; } // If report was exported
        public long ExecutionTimeMs { get; set; }
    }
}
