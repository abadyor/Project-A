/* eslint-disable @typescript-eslint/no-explicit-any */
/* eslint-disable @typescript-eslint/no-unused-vars */
import api from '../lib/axios';

export interface AuditLog {
    id: number;
    userId?: number;
    username?: string;
    entityType: string;
    entityId?: number;
    action: string;
    oldValues?: string;
    newValues?: string;
    changes?: string;
    companyId?: number;
    companyName?: string;
    ipAddress?: string;
    userAgent?: string;
    description?: string;
    actionDate: string;
}

export interface AuditLogFilter {
    userId?: number;
    entityType?: string;
    action?: string;
    companyId?: number;
    startDate?: string;
    endDate?: string;
}

// Enhanced Audit Entry Interfaces
export const AuditAction = {
    Create: 'Create',
    Update: 'Update',
    Delete: 'Delete',
    View: 'View',
    Post: 'Post',
    Approve: 'Approve',
    Reject: 'Reject',
    Login: 'Login',
    Logout: 'Logout',
    Export: 'Export',
    Import: 'Import',
    SystemEvent: 'SystemEvent',
    ConfigurationChange: 'ConfigurationChange',
    PasswordChange: 'PasswordChange',
    RoleAssignment: 'RoleAssignment'
} as const;

export const AuditSeverity = {
    Low: 'Low',
    Medium: 'Medium',
    High: 'High',
    Critical: 'Critical'
} as const;

export interface AuditEntryDto {
    id: number;
    tableName: string;
    recordId: string;
    action: string;
    userId?: string;
    user?: string;
    companyId?: number;
    company?: string;
    oldValues?: string;
    newValues?: string;
    changedColumns?: string;
    timestamp: string;
    ipAddress: string;
    userAgent?: string;
    sessionId?: string;
    transactionId?: string;
    correlationId?: string;
    module?: string;
    subModule?: string;
    actionDetails?: string;
    severity: string;
    isSensitive: boolean;
    hasChanges: boolean;
    isSystemAction: boolean;
    actionDescription: string;
    createdAt: string;
    createdBy?: string;
}

export interface CreateAuditEntryDto {
    tableName: string;
    recordId: string;
    action: string;
    userId?: string;
    companyId?: number;
    oldValues?: string;
    newValues?: string;
    changedColumns?: string;
    ipAddress: string;
    userAgent?: string;
    sessionId?: string;
    transactionId?: string;
    correlationId?: string;
    module?: string;
    subModule?: string;
    actionDetails?: string;
    severity?: string;
    isSensitive?: boolean;
    isSystemAction?: boolean;
    actionDescription: string;
}

export interface UpdateAuditEntryDto {
    action?: string;
    oldValues?: string;
    newValues?: string;
    changedColumns?: string;
    actionDetails?: string;
    severity?: string;
    isSensitive?: boolean;
    actionDescription?: string;
}

// Audit Configuration Interfaces
export interface AuditConfigurationDto {
    id: number;
    entityName: string;
    enableAuditing: boolean;
    auditReads: boolean;
    auditCreates: boolean;
    auditUpdates: boolean;
    auditDeletes: boolean;
    excludedColumns?: string;
    lastModified: string;
    modifiedBy?: string;
    createdAt: string;
    createdBy?: string;
}

export interface CreateAuditConfigurationDto {
    entityName: string;
    enableAuditing?: boolean;
    auditReads?: boolean;
    auditCreates?: boolean;
    auditUpdates?: boolean;
    auditDeletes?: boolean;
    excludedColumns?: string;
}

export interface UpdateAuditConfigurationDto {
    enableAuditing?: boolean;
    auditReads?: boolean;
    auditCreates?: boolean;
    auditUpdates?: boolean;
    auditDeletes?: boolean;
    excludedColumns?: string;
}

// Audit Report Interfaces
export interface AuditReportDto {
    id: number;
    reportName: string;
    reportNameAR?: string;
    description?: string;
    query: string;
    parameters?: string;
    createdBy: string;
    createdDate: string;
    isPublic: boolean;
    isActive: boolean;
    schedule?: string;
    recipients?: string;
    createdAt: string;
    createdByUser?: string;
}

export interface CreateAuditReportDto {
    reportName: string;
    reportNameAR?: string;
    description?: string;
    query: string;
    parameters?: string;
    isPublic?: boolean;
    isActive?: boolean;
    schedule?: string;
    recipients?: string;
}

export interface UpdateAuditReportDto {
    reportName?: string;
    reportNameAR?: string;
    description?: string;
    query?: string;
    parameters?: string;
    isPublic?: boolean;
    isActive?: boolean;
    schedule?: string;
    recipients?: string;
}

export interface ExecuteReportDto {
    reportId: number;
    parameters?: Record<string, any>;
}

export interface AuditReportExecutionResultDto {
    reportId: number;
    reportName: string;
    executedAt: string;
    executedBy: string;
    parameters?: Record<string, any>;
    data: any[];
    recordCount: number;
}

// Security Event Interfaces
export const SecurityEventType = {
    LoginSuccess: 'LoginSuccess',
    LoginFailed: 'LoginFailed',
    Logout: 'Logout',
    PasswordChange: 'PasswordChange',
    AccessDenied: 'AccessDenied',
    DataBreachAttempt: 'DataBreachAttempt',
    SystemError: 'SystemError',
    ConfigurationChange: 'ConfigurationChange',
    SuspiciousActivity: 'SuspiciousActivity',
    IPBlocked: 'IPBlocked',
    UserBlocked: 'UserBlocked'
} as const;

export const SecuritySeverity = {
    Information: 'Information',
    Warning: 'Warning',
    Error: 'Error',
    Critical: 'Critical'
} as const;

export interface SecurityEventDto {
    id: number;
    eventType: string;
    severity: string;
    userId?: string;
    user?: string;
    companyId?: number;
    company?: string;
    ipAddress: string;
    userAgent?: string;
    sessionId?: string;
    description: string;
    details?: string;
    eventTime: string;
    location?: string;
    riskScore: number;
    isBlocked: boolean;
    blockReason?: string;
    alertSent: boolean;
    alertSentTime?: string;
    responseAction?: string;
    correlationId?: string;
    requiresAttention: boolean;
    severityText: string;
    isRecent: boolean;
    createdAt: string;
    createdBy?: string;
}

export interface CreateSecurityEventDto {
    eventType: string;
    severity: string;
    userId?: string;
    companyId?: number;
    ipAddress: string;
    userAgent?: string;
    sessionId?: string;
    description: string;
    details?: string;
    location?: string;
    riskScore?: number;
    isBlocked?: boolean;
    blockReason?: string;
    alertSent?: boolean;
    responseAction?: string;
    correlationId?: string;
}

export interface UpdateSecurityEventDto {
    eventType?: string;
    severity?: string;
    description?: string;
    details?: string;
    riskScore?: number;
    isBlocked?: boolean;
    blockReason?: string;
    alertSent?: boolean;
    responseAction?: string;
}

// Security Settings Interfaces
export interface SecuritySettingsDto {
    id: number;
    enableTwoFactorAuth: boolean;
    passwordMinLength: number;
    requireSpecialChars: boolean;
    requireNumbers: boolean;
    requireUppercase: boolean;
    requireLowercase: boolean;
    passwordExpiryDays: number;
    maxLoginAttempts: number;
    lockoutDurationMinutes: number;
    enableRateLimiting: boolean;
    maxRequestsPerMinute: number;
    enableSessionTimeout: boolean;
    sessionTimeoutMinutes: number;
    enableAuditLogging: boolean;
    auditRetentionDays: number;
    enableIPBlocking: boolean;
    maxFailedAttemptsBeforeBlock: number;
    ipBlockDurationHours: number;
    lastModified: string;
    modifiedBy?: string;
    createdAt: string;
    createdBy?: string;
}

export interface CreateSecuritySettingsDto {
    enableTwoFactorAuth?: boolean;
    passwordMinLength?: number;
    requireSpecialChars?: boolean;
    requireNumbers?: boolean;
    requireUppercase?: boolean;
    requireLowercase?: boolean;
    passwordExpiryDays?: number;
    maxLoginAttempts?: number;
    lockoutDurationMinutes?: number;
    enableRateLimiting?: boolean;
    maxRequestsPerMinute?: number;
    enableSessionTimeout?: boolean;
    sessionTimeoutMinutes?: number;
    enableAuditLogging?: boolean;
    auditRetentionDays?: number;
    enableIPBlocking?: boolean;
    maxFailedAttemptsBeforeBlock?: number;
    ipBlockDurationHours?: number;
}

export interface UpdateSecuritySettingsDto extends CreateSecuritySettingsDto {
    id: number;
}

// Blocked IP Interfaces
export interface BlockedIPDto {
    id: number;
    ipAddress: string;
    reason: string;
    blockedDate: string;
    unblockDate?: string;
    blockedBy?: string;
    relatedEventId?: string;
    isActive: boolean;
    createdAt: string;
    createdBy?: string;
}

export interface CreateBlockedIPDto {
    ipAddress: string;
    reason: string;
    unblockDate?: string;
    relatedEventId?: string;
}

export interface UpdateBlockedIPDto {
    ipAddress?: string;
    reason?: string;
    unblockDate?: string;
}

// Security Alert Rule Interfaces
export interface SecurityAlertRuleDto {
    id: number;
    ruleName: string;
    description?: string;
    eventType: string;
    minSeverity: string;
    condition?: string;
    alertMethod: string;
    recipients?: string;
    isActive: boolean;
    createdBy: string;
    createdDate: string;
    lastModifiedDate?: string;
    modifiedBy?: string;
    createdAt: string;
    createdByUser?: string;
}

export interface CreateSecurityAlertRuleDto {
    ruleName: string;
    description?: string;
    eventType: string;
    minSeverity: string;
    condition?: string;
    alertMethod?: string;
    recipients?: string;
    isActive?: boolean;
}

export interface UpdateSecurityAlertRuleDto {
    ruleName?: string;
    description?: string;
    eventType?: string;
    minSeverity?: string;
    condition?: string;
    alertMethod?: string;
    recipients?: string;
    isActive?: boolean;
}

// Dashboard DTOs
export interface AuditSummaryDto {
    totalEntries: number;
    todayEntries: number;
    criticalEntries: number;
    topActions: Record<string, number>;
    topUsers: Record<string, number>;
    recentEntries: AuditEntryDto[];
}

export interface SecurityDashboardDto {
    totalEventsToday: number;
    criticalEventsToday: number;
    warningEventsToday: number;
    errorEventsToday: number;
    activeBlockedIPs: number;
    eventsByType: Record<string, number>;
    eventsBySeverity: Record<string, number>;
    recentEvents: RecentSecurityEventDto[];
}

export interface RecentSecurityEventDto {
    id: number;
    eventType: string;
    severity: string;
    description: string;
    eventTime: string;
    userId?: string;
    userName?: string;
}

export interface DateRangeDto {
    startDate: string;
    endDate: string;
}

// Legacy Audit Service (for backward compatibility)
class LegacyAuditService {
    private readonly endpoint = '/Security/audit-logs';

    getAll = async (filter?: AuditLogFilter): Promise<AuditLog[]> => {
        const params = new URLSearchParams();
        if (filter?.userId) params.append('userId', filter.userId.toString());
        if (filter?.entityType) params.append('entityType', filter.entityType);
        if (filter?.action) params.append('action', filter.action);
        if (filter?.companyId) params.append('companyId', filter.companyId.toString());
        if (filter?.startDate) params.append('startDate', filter.startDate);
        if (filter?.endDate) params.append('endDate', filter.endDate);

        const queryString = params.toString();
        const url = queryString ? `${this.endpoint}?${queryString}` : this.endpoint;

        const response = await api.get<AuditLog[]>(url);
        return response.data;
    };

    getById = async (id: number): Promise<AuditLog> => {
        const response = await api.get<AuditLog>(`${this.endpoint}/${id}`);
        return response.data;
    };
}

// Enhanced Audit Service
class AuditService {
    private readonly endpoint = '/Audit/entries';

    async getAll(filter?: AuditLogFilter): Promise<AuditEntryDto[]> {
        const params = new URLSearchParams();
        if (filter?.userId) params.append('userId', filter.userId.toString());
        if (filter?.entityType) params.append('tableName', filter.entityType);
        if (filter?.action) params.append('action', filter.action);
        if (filter?.companyId) params.append('companyId', filter.companyId.toString());
        if (filter?.startDate) params.append('startDate', filter.startDate);
        if (filter?.endDate) params.append('endDate', filter.endDate);

        const queryString = params.toString();
        const url = queryString ? `${this.endpoint}?${queryString}` : this.endpoint;

        const response = await api.get<AuditEntryDto[]>(url);
        return response.data;
    }

    async getById(id: number): Promise<AuditEntryDto> {
        const response = await api.get<AuditEntryDto>(`${this.endpoint}/${id}`);
        return response.data;
    }

    async create(dto: CreateAuditEntryDto): Promise<AuditEntryDto> {
        const response = await api.post<AuditEntryDto>(this.endpoint, dto);
        return response.data;
    }

    async update(id: number, dto: UpdateAuditEntryDto): Promise<void> {
        await api.put(`${this.endpoint}/${id}`, dto);
    }

    async delete(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/${id}`);
    }

    async getByTable(tableName: string): Promise<AuditEntryDto[]> {
        const response = await api.get<AuditEntryDto[]>(`${this.endpoint}/table/${tableName}`);
        return response.data;
    }

    async getByUser(userId: string): Promise<AuditEntryDto[]> {
        const response = await api.get<AuditEntryDto[]>(`${this.endpoint}/user/${userId}`);
        return response.data;
    }

    async getCriticalEvents(): Promise<AuditEntryDto[]> {
        const response = await api.get<AuditEntryDto[]>(`${this.endpoint}/critical`);
        return response.data;
    }

    async getSummary(): Promise<AuditSummaryDto> {
        const response = await api.get<AuditSummaryDto>(`${this.endpoint}/summary`);
        return response.data;
    }
}

// Audit Configuration Service
class AuditConfigurationService {
    private readonly endpoint = '/Security/audit-configurations';

    async getAll(): Promise<AuditConfigurationDto[]> {
        const response = await api.get<AuditConfigurationDto[]>(this.endpoint);
        return response.data;
    }

    async getById(id: number): Promise<AuditConfigurationDto> {
        const response = await api.get<AuditConfigurationDto>(`${this.endpoint}/${id}`);
        return response.data;
    }

    async getByEntity(entityName: string): Promise<AuditConfigurationDto> {
        const response = await api.get<AuditConfigurationDto>(`${this.endpoint}/entity/${entityName}`);
        return response.data;
    }

    async create(dto: CreateAuditConfigurationDto): Promise<AuditConfigurationDto> {
        const response = await api.post<AuditConfigurationDto>(this.endpoint, dto);
        return response.data;
    }

    async update(id: number, dto: UpdateAuditConfigurationDto): Promise<void> {
        await api.put(`${this.endpoint}/${id}`, dto);
    }

    async delete(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/${id}`);
    }

    async enableAuditing(entityName: string): Promise<void> {
        await api.put(`${this.endpoint}/entity/${entityName}/enable`);
    }

    async disableAuditing(entityName: string): Promise<void> {
        await api.put(`${this.endpoint}/entity/${entityName}/disable`);
    }
}

// Audit Report Service
class AuditReportService {
    private readonly endpoint = '/Security/audit-reports';

    async getAll(): Promise<AuditReportDto[]> {
        const response = await api.get<AuditReportDto[]>(this.endpoint);
        return response.data;
    }

    async getById(id: number): Promise<AuditReportDto> {
        const response = await api.get<AuditReportDto>(`${this.endpoint}/${id}`);
        return response.data;
    }

    async getPublic(): Promise<AuditReportDto[]> {
        const response = await api.get<AuditReportDto[]>(`${this.endpoint}/public`);
        return response.data;
    }

    async create(dto: CreateAuditReportDto): Promise<AuditReportDto> {
        const response = await api.post<AuditReportDto>(this.endpoint, dto);
        return response.data;
    }

    async update(id: number, dto: UpdateAuditReportDto): Promise<void> {
        await api.put(`${this.endpoint}/${id}`, dto);
    }

    async delete(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/${id}`);
    }

    async execute(dto: ExecuteReportDto): Promise<AuditReportExecutionResultDto> {
        const response = await api.post<AuditReportExecutionResultDto>(`${this.endpoint}/execute`, dto);
        return response.data;
    }

    async getExecutions(reportId: number): Promise<any[]> {
        const response = await api.get<any[]>(`${this.endpoint}/${reportId}/executions`);
        return response.data;
    }
}

// Security Event Service
class SecurityEventService {
    private readonly endpoint = '/Security/events';

    async getAll(): Promise<SecurityEventDto[]> {
        const response = await api.get<SecurityEventDto[]>(this.endpoint);
        return response.data;
    }

    async getById(id: number): Promise<SecurityEventDto> {
        const response = await api.get<SecurityEventDto>(`${this.endpoint}/${id}`);
        return response.data;
    }

    async create(dto: CreateSecurityEventDto): Promise<SecurityEventDto> {
        const response = await api.post<SecurityEventDto>(this.endpoint, dto);
        return response.data;
    }

    async update(id: number, dto: UpdateSecurityEventDto): Promise<void> {
        await api.put(`${this.endpoint}/${id}`, dto);
    }

    async delete(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/${id}`);
    }

    async getByType(eventType: string): Promise<SecurityEventDto[]> {
        const response = await api.get<SecurityEventDto[]>(`${this.endpoint}/type/${eventType}`);
        return response.data;
    }

    async getCritical(): Promise<SecurityEventDto[]> {
        const response = await api.get<SecurityEventDto[]>(`${this.endpoint}/critical`);
        return response.data;
    }

    async getRecent(): Promise<SecurityEventDto[]> {
        const response = await api.get<SecurityEventDto[]>(`${this.endpoint}/recent`);
        return response.data;
    }

    async getDashboard(): Promise<any> {
        const response = await api.get<any>('/Security/dashboard');
        return response.data;
    }

    async blockIP(ipAddress: string, reason: string): Promise<void> {
        await api.post(`${this.endpoint}/block-ip`, { ipAddress, reason });
    }

    async unblockIP(ipAddress: string): Promise<void> {
        await api.delete(`${this.endpoint}/block-ip/${ipAddress}`);
    }
}

// Security Settings Service
class SecuritySettingsService {
    private readonly endpoint = '/Security/settings';

    async get(): Promise<SecuritySettingsDto> {
        const response = await api.get<SecuritySettingsDto>(this.endpoint);
        return response.data;
    }

    async update(dto: UpdateSecuritySettingsDto): Promise<void> {
        await api.put(this.endpoint, dto);
    }

    async resetToDefaults(): Promise<void> {
        await api.post(`${this.endpoint}/reset`);
    }
}

// Blocked IP Service
class BlockedIPService {
    private readonly endpoint = '/Security/blocked-ips';

    async getAll(): Promise<BlockedIPDto[]> {
        const response = await api.get<BlockedIPDto[]>(this.endpoint);
        return response.data;
    }

    async getById(id: number): Promise<BlockedIPDto> {
        const response = await api.get<BlockedIPDto>(`${this.endpoint}/${id}`);
        return response.data;
    }

    async getActive(): Promise<BlockedIPDto[]> {
        const response = await api.get<BlockedIPDto[]>(`${this.endpoint}/active`);
        return response.data;
    }

    async create(dto: CreateBlockedIPDto): Promise<BlockedIPDto> {
        const response = await api.post<BlockedIPDto>(this.endpoint, dto);
        return response.data;
    }

    async update(id: number, dto: UpdateBlockedIPDto): Promise<void> {
        await api.put(`${this.endpoint}/${id}`, dto);
    }

    async delete(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/${id}`);
    }

    async unblock(id: number): Promise<void> {
        await api.put(`${this.endpoint}/${id}/unblock`);
    }

    async isBlocked(ipAddress: string): Promise<boolean> {
        const response = await api.get<boolean>(`${this.endpoint}/check/${ipAddress}`);
        return response.data;
    }
}

// Security Alert Rule Service
class SecurityAlertRuleService {
    private readonly endpoint = '/Security/alert-rules';

    async getAll(): Promise<SecurityAlertRuleDto[]> {
        const response = await api.get<SecurityAlertRuleDto[]>(this.endpoint);
        return response.data;
    }

    async getById(id: number): Promise<SecurityAlertRuleDto> {
        const response = await api.get<SecurityAlertRuleDto>(`${this.endpoint}/${id}`);
        return response.data;
    }

    async getActive(): Promise<SecurityAlertRuleDto[]> {
        const response = await api.get<SecurityAlertRuleDto[]>(`${this.endpoint}/active`);
        return response.data;
    }

    async create(dto: CreateSecurityAlertRuleDto): Promise<SecurityAlertRuleDto> {
        const response = await api.post<SecurityAlertRuleDto>(this.endpoint, dto);
        return response.data;
    }

    async update(id: number, dto: UpdateSecurityAlertRuleDto): Promise<void> {
        await api.put(`${this.endpoint}/${id}`, dto);
    }

    async delete(id: number): Promise<void> {
        await api.delete(`${this.endpoint}/${id}`);
    }

    async activate(id: number): Promise<void> {
        await api.put(`${this.endpoint}/${id}/activate`);
    }

    async deactivate(id: number): Promise<void> {
        await api.put(`${this.endpoint}/${id}/deactivate`);
    }

    async testRule(id: number): Promise<void> {
        await api.post(`${this.endpoint}/${id}/test`);
    }
}

export const legacyAuditService = new LegacyAuditService();
export const auditService = new AuditService();
export const auditConfigurationService = new AuditConfigurationService();
export const auditReportService = new AuditReportService();
export const securityEventService = new SecurityEventService();
export const securitySettingsService = new SecuritySettingsService();
export const blockedIPService = new BlockedIPService();
export const securityAlertRuleService = new SecurityAlertRuleService();

// Backward compatibility
export default legacyAuditService;

