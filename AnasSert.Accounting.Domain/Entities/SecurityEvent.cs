using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum SecurityEventType
    {
        // Authentication events
        LoginSuccess,
        LoginFailure,
        Logout,
        PasswordChange,
        PasswordReset,

        // Authorization events
        AccessGranted,
        AccessDenied,
        PermissionChanged,

        // System events
        RateLimitExceeded,
        SuspiciousActivity,
        BruteForceAttempt,

        // Data events
        DataExported,
        DataImported,
        SensitiveDataAccess,

        // Security incidents
        SQLInjectionAttempt,
        XSSAttempt,
        CSRFAttempt,
        SessionHijacking,

        // Compliance events
        AuditLogAccess,
        SecurityPolicyViolation,
        RetentionPolicyApplied
    }

    public enum SecuritySeverity
    {
        Information,
        Warning,
        Error,
        Critical
    }

    public class SecurityEvent : BaseEntity
    {
        public SecurityEventType EventType { get; set; }
        public SecuritySeverity Severity { get; set; } = SecuritySeverity.Information;

        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public int? CompanyId { get; set; }
        public Company? Company { get; set; }

        public string IPAddress { get; set; } = string.Empty;
        public string? UserAgent { get; set; }
        public string? SessionId { get; set; }

        public string Description { get; set; } = string.Empty;
        public string? Details { get; set; } // Additional JSON details

        public DateTime EventTime { get; set; } = DateTime.UtcNow;
        public string? Location { get; set; } // Geographic location if available

        // Risk assessment
        public int RiskScore { get; set; } = 0; // 0-100
        public bool IsBlocked { get; set; } = false;
        public string? BlockReason { get; set; }

        // Response actions
        public bool AlertSent { get; set; } = false;
        public DateTime? AlertSentTime { get; set; }
        public string? ResponseAction { get; set; } // What was done in response

        // For correlation
        public string? CorrelationId { get; set; }
        public string? RelatedEventId { get; set; }

        // Calculated properties
        public bool RequiresAttention => Severity == SecuritySeverity.Critical ||
                                       (Severity == SecuritySeverity.Error && RiskScore > 70);
        public string SeverityText => Severity.ToString();
        public bool IsRecent => (DateTime.UtcNow - EventTime).TotalHours < 24;
    }

    public class SecurityAlertRule : BaseEntity
    {
        public string RuleName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public SecurityEventType EventType { get; set; }
        public SecuritySeverity MinSeverity { get; set; } = SecuritySeverity.Warning;

        public string? Conditions { get; set; } // JSON conditions for triggering
        public int Threshold { get; set; } = 1; // Number of events to trigger
        public TimeSpan TimeWindow { get; set; } = TimeSpan.FromHours(1);

        public bool IsActive { get; set; } = true;
        public string? Recipients { get; set; } // Email addresses
        public string? Actions { get; set; } // JSON actions to take

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public string? CreatedBy { get; set; }
    }

    public class SecuritySettings : BaseEntity
    {
        public bool EnableTwoFactorAuth { get; set; } = false;
        public int PasswordMinLength { get; set; } = 8;
        public bool RequireSpecialChars { get; set; } = true;
        public bool RequireNumbers { get; set; } = true;
        public bool RequireUppercase { get; set; } = true;
        public bool RequireLowercase { get; set; } = true;

        public int PasswordExpiryDays { get; set; } = 90;
        public int MaxLoginAttempts { get; set; } = 5;
        public int LockoutDurationMinutes { get; set; } = 30;

        public bool EnableRateLimiting { get; set; } = true;
        public int MaxRequestsPerMinute { get; set; } = 100;
        public int MaxRequestsPerHour { get; set; } = 1000;

        public bool EnableSessionTimeout { get; set; } = true;
        public int SessionTimeoutMinutes { get; set; } = 30;

        public bool EnableAuditLogging { get; set; } = true;
        public int AuditRetentionDays { get; set; } = 2555;

        public bool EnableIPBlocking { get; set; } = true;
        public int MaxFailedAttemptsBeforeBlock { get; set; } = 10;
        public int IPBlockDurationHours { get; set; } = 24;

        public DateTime LastModified { get; set; } = DateTime.UtcNow;
        public string? ModifiedBy { get; set; }
    }

    public class BlockedIP : BaseEntity
    {
        public string IPAddress { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public DateTime BlockedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UnblockDate { get; set; }

        public string? BlockedBy { get; set; }
        public string? RelatedEventId { get; set; }

        public bool IsActive => UnblockDate == null || UnblockDate > DateTime.UtcNow;
    }
}




