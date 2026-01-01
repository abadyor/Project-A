using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    // Audit Entry DTOs
    public class AuditEntryDto
    {
        public int Id { get; set; }
        public string TableName { get; set; } = string.Empty;
        public string RecordId { get; set; } = string.Empty;
        public AuditAction Action { get; set; }
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public int? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? ChangedColumns { get; set; }
        public DateTime Timestamp { get; set; }
        public string IPAddress { get; set; } = string.Empty;
        public string? UserAgent { get; set; }
        public string? SessionId { get; set; }
        public string? TransactionId { get; set; }
        public string? CorrelationId { get; set; }
        public string? Module { get; set; }
        public string? SubModule { get; set; }
        public string? ActionDetails { get; set; }
        public AuditSeverity Severity { get; set; } = AuditSeverity.Low;
        public bool IsSensitive { get; set; } = false;
        public bool HasChanges { get; set; }
        public bool IsSystemAction { get; set; }
        public string ActionDescription { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateAuditEntryDto
    {
        public string TableName { get; set; } = string.Empty;
        public string RecordId { get; set; } = string.Empty;
        public AuditAction Action { get; set; }
        public string? UserId { get; set; }
        public int? CompanyId { get; set; }
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? ChangedColumns { get; set; }
        public string IPAddress { get; set; } = string.Empty;
        public string? UserAgent { get; set; }
        public string? SessionId { get; set; }
        public string? Module { get; set; }
        public string? SubModule { get; set; }
        public string? ActionDetails { get; set; }
        public AuditSeverity Severity { get; set; } = AuditSeverity.Low;
        public bool IsSensitive { get; set; } = false;
    }

    public class UpdateAuditEntryDto
    {
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? ChangedColumns { get; set; }
        public AuditSeverity? Severity { get; set; }
        public bool? IsSensitive { get; set; }
    }

    // Audit Report DTOs
    public class AuditReportDto
    {
        public int Id { get; set; }
        public string ReportName { get; set; } = string.Empty;
        public string ReportNameAR { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Query { get; set; } = string.Empty;
        public string Parameters { get; set; } = string.Empty;
        public int CreatedById { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsPublic { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public string? Schedule { get; set; }
        public string? Recipients { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateAuditReportDto
    {
        public string ReportName { get; set; } = string.Empty;
        public string ReportNameAR { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Query { get; set; } = string.Empty;
        public string Parameters { get; set; } = string.Empty;
        public bool IsPublic { get; set; } = false;
        public string? Schedule { get; set; }
        public string? Recipients { get; set; }
    }

    public class UpdateAuditReportDto
    {
        public string? ReportName { get; set; }
        public string? ReportNameAR { get; set; }
        public string? Description { get; set; }
        public string? Query { get; set; }
        public string? Parameters { get; set; }
        public bool? IsPublic { get; set; }
        public bool? IsActive { get; set; }
        public string? Schedule { get; set; }
        public string? Recipients { get; set; }
    }

    public class ExecuteReportDto
    {
        public Dictionary<string, object> Parameters { get; set; } = new Dictionary<string, object>();
        public string? Format { get; set; } = "json"; // json, csv, pdf, excel
        public bool IncludeHeaders { get; set; } = true;
    }

    public class AuditReportExecutionResultDto
    {
        public int ReportId { get; set; }
        public string? ReportName { get; set; }
        public DateTime ExecutionTime { get; set; }
        public int RecordsFound { get; set; }
        public string Status { get; set; } = string.Empty;
        public long ExecutionTimeMs { get; set; }
        public List<Dictionary<string, object>> Results { get; set; } = new List<Dictionary<string, object>>();
        public string? ErrorMessage { get; set; }
    }

    // Security Event DTOs
    public class SecurityEventDto
    {
        public int Id { get; set; }
        public SecurityEventType EventType { get; set; }
        public SecuritySeverity Severity { get; set; } = SecuritySeverity.Information;
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public int? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public string IPAddress { get; set; } = string.Empty;
        public string? UserAgent { get; set; }
        public string? SessionId { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? Details { get; set; }
        public DateTime EventTime { get; set; }
        public string? Location { get; set; }
        public int RiskScore { get; set; } = 0;
        public bool IsBlocked { get; set; } = false;
        public string? BlockReason { get; set; }
        public bool AlertSent { get; set; } = false;
        public DateTime? AlertSentTime { get; set; }
        public string? ResponseAction { get; set; }
        public string? CorrelationId { get; set; }
        public bool RequiresAttention { get; set; }
        public string SeverityText { get; set; } = string.Empty;
        public bool IsRecent { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateSecurityEventDto
    {
        [JsonPropertyName("eventType")]
        public string EventType { get; set; } = string.Empty; // Changed from SecurityEventType to string
        [JsonPropertyName("severity")]
        public string Severity { get; set; } = "Information"; // Changed from SecuritySeverity to string
        [JsonPropertyName("userId")]
        public int? UserId { get; set; }
        [JsonPropertyName("companyId")]
        public int? CompanyId { get; set; }
        [JsonPropertyName("ipAddress")]
        public string IPAddress { get; set; } = string.Empty;
        [JsonPropertyName("userAgent")]
        public string? UserAgent { get; set; }
        [JsonPropertyName("sessionId")]
        public string? SessionId { get; set; }
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;
        [JsonPropertyName("details")]
        public string? Details { get; set; }
        [JsonPropertyName("riskScore")]
        public int RiskScore { get; set; } = 0;
        [JsonPropertyName("isBlocked")]
        public bool IsBlocked { get; set; } = false;
        [JsonPropertyName("blockReason")]
        public string? BlockReason { get; set; }
        [JsonPropertyName("correlationId")]
        public string? CorrelationId { get; set; }
    }

    public class UpdateSecurityEventDto
    {
        public SecuritySeverity? Severity { get; set; }
        public string? Details { get; set; }
        public int? RiskScore { get; set; }
        public bool? IsBlocked { get; set; }
        public string? BlockReason { get; set; }
        public bool? AlertSent { get; set; }
        public string? ResponseAction { get; set; }
    }

    // Security Settings DTOs
    public class SecuritySettingsDto
    {
        public int Id { get; set; }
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

    public class CreateSecuritySettingsDto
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
        public bool EnableSessionTimeout { get; set; } = true;
        public int SessionTimeoutMinutes { get; set; } = 30;
        public bool EnableAuditLogging { get; set; } = true;
        public int AuditRetentionDays { get; set; } = 2555;
        public bool EnableIPBlocking { get; set; } = true;
        public int MaxFailedAttemptsBeforeBlock { get; set; } = 10;
        public int IPBlockDurationHours { get; set; } = 24;
    }

    public class UpdateSecuritySettingsDto
    {
        public bool? EnableTwoFactorAuth { get; set; }
        public int? PasswordMinLength { get; set; }
        public bool? RequireSpecialChars { get; set; }
        public bool? RequireNumbers { get; set; }
        public bool? RequireUppercase { get; set; }
        public bool? RequireLowercase { get; set; }
        public int? PasswordExpiryDays { get; set; }
        public int? MaxLoginAttempts { get; set; }
        public int? LockoutDurationMinutes { get; set; }
        public bool? EnableRateLimiting { get; set; }
        public int? MaxRequestsPerMinute { get; set; }
        public bool? EnableSessionTimeout { get; set; }
        public int? SessionTimeoutMinutes { get; set; }
        public bool? EnableAuditLogging { get; set; }
        public int? AuditRetentionDays { get; set; }
        public bool? EnableIPBlocking { get; set; }
        public int? MaxFailedAttemptsBeforeBlock { get; set; }
        public int? IPBlockDurationHours { get; set; }
    }

    // Blocked IP DTOs
    public class BlockedIPDto
    {
        public int Id { get; set; }
        public string IPAddress { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public DateTime BlockedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UnblockDate { get; set; }
        public string? BlockedBy { get; set; }
        public string? RelatedEventId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateBlockedIPDto
    {
        public string IPAddress { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public DateTime? UnblockDate { get; set; }
    }

    public class UpdateBlockedIPDto
    {
        public string? Reason { get; set; }
        public DateTime? UnblockDate { get; set; }
    }

    // Audit Configuration DTOs
    public class AuditConfigurationDto
    {
        public int Id { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public bool EnableAuditing { get; set; } = true;
        public bool AuditReads { get; set; } = false;
        public bool AuditCreates { get; set; } = true;
        public bool AuditUpdates { get; set; } = true;
        public bool AuditDeletes { get; set; } = true;
        public string? ExcludedColumns { get; set; }
        public DateTime LastModified { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateAuditConfigurationDto
    {
        public string EntityName { get; set; } = string.Empty;
        public bool EnableAuditing { get; set; } = true;
        public bool AuditReads { get; set; } = false;
        public bool AuditCreates { get; set; } = true;
        public bool AuditUpdates { get; set; } = true;
        public bool AuditDeletes { get; set; } = true;
        public string? ExcludedColumns { get; set; }
    }

    public class UpdateAuditConfigurationDto
    {
        public bool? EnableAuditing { get; set; }
        public bool? AuditReads { get; set; }
        public bool? AuditCreates { get; set; }
        public bool? AuditUpdates { get; set; }
        public bool? AuditDeletes { get; set; }
        public string? ExcludedColumns { get; set; }
    }

    // Audit Report Execution DTOs
    public class AuditReportExecutionDto
    {
        public int Id { get; set; }
        public int AuditReportId { get; set; }
        public string ReportName { get; set; } = string.Empty;
        public DateTime ExecutionTime { get; set; }
        public string? ExecutedBy { get; set; }
        public string? ParametersUsed { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? FilePath { get; set; }
        public string? ErrorMessage { get; set; }
        public long ExecutionTimeMs { get; set; }
        public int RecordsFound { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateAuditReportExecutionDto
    {
        public int AuditReportId { get; set; }
        public string? ExecutedBy { get; set; }
        public string? ParametersUsed { get; set; }
        public string Status { get; set; } = "Success";
        public string? FilePath { get; set; }
        public string? ErrorMessage { get; set; }
        public long ExecutionTimeMs { get; set; }
        public int RecordsFound { get; set; }
    }

    public class UpdateAuditReportExecutionDto
    {
        public string? Status { get; set; }
        public string? ErrorMessage { get; set; }
        public long? ExecutionTimeMs { get; set; }
        public int? RecordsFound { get; set; }
    }

    // Security Alert Rule DTOs
    public class SecurityAlertRuleDto
    {
        public int Id { get; set; }
        public string RuleName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public SecurityEventType EventType { get; set; }
        public SecuritySeverity MinSeverity { get; set; } = SecuritySeverity.Warning;
        public string? Condition { get; set; }
        public string AlertMethod { get; set; } = "Email";
        public string? Recipients { get; set; }
        public bool IsActive { get; set; } = true;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateSecurityAlertRuleDto
    {
        public string RuleName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public SecurityEventType EventType { get; set; }
        public SecuritySeverity MinSeverity { get; set; } = SecuritySeverity.Warning;
        public string? Condition { get; set; }
        public string AlertMethod { get; set; } = "Email";
        public string? Recipients { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateSecurityAlertRuleDto
    {
        public string? RuleName { get; set; }
        public string? Description { get; set; }
        public SecurityEventType? EventType { get; set; }
        public SecuritySeverity? MinSeverity { get; set; }
        public string? Condition { get; set; }
        public string? AlertMethod { get; set; }
        public string? Recipients { get; set; }
        public bool? IsActive { get; set; }
    }

    // Summary and Dashboard DTOs
    public class AuditSummaryDto
    {
        public int TotalEntries { get; set; }
        public Dictionary<AuditAction, int> EntriesByAction { get; set; } = new Dictionary<AuditAction, int>();
        public Dictionary<AuditSeverity, int> EntriesBySeverity { get; set; } = new Dictionary<AuditSeverity, int>();
        public Dictionary<string, int> TopUsers { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> TopTables { get; set; } = new Dictionary<string, int>();
        public DateRangeDto DateRange { get; set; } = new DateRangeDto();
    }

    public class SecurityDashboardDto
    {
        public int TotalEventsToday { get; set; }
        public int CriticalEventsToday { get; set; }
        public int WarningEventsToday { get; set; }
        public int ErrorEventsToday { get; set; }
        public int ActiveBlockedIPs { get; set; }
        public Dictionary<string, int> EventsByType { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> EventsBySeverity { get; set; } = new Dictionary<string, int>();
        public List<RecentSecurityEventDto> RecentEvents { get; set; } = new List<RecentSecurityEventDto>();
    }

    public class RecentSecurityEventDto
    {
        public int Id { get; set; }
        public SecurityEventType EventType { get; set; }
        public SecuritySeverity Severity { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime EventTime { get; set; }
        public string? UserId { get; set; }
        public string? UserName { get; set; }
    }

    public class DateRangeDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
