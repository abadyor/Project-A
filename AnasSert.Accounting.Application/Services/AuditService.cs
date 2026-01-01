using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Application.Services
{
    public interface IAuditService :
        IGenericService<AuditEntry, AuditEntryDto, CreateAuditEntryDto, UpdateAuditEntryDto>,
        IGenericService<AuditConfiguration, AuditConfigurationDto, CreateAuditConfigurationDto, UpdateAuditConfigurationDto>,
        IGenericService<AuditReport, AuditReportDto, CreateAuditReportDto, UpdateAuditReportDto>,
        IGenericService<AuditReportExecution, AuditReportExecutionDto, CreateAuditReportExecutionDto, UpdateAuditReportExecutionDto>,
        IGenericService<SecurityEvent, SecurityEventDto, CreateSecurityEventDto, UpdateSecurityEventDto>,
        IGenericService<SecurityAlertRule, SecurityAlertRuleDto, CreateSecurityAlertRuleDto, UpdateSecurityAlertRuleDto>,
        IGenericService<SecuritySettings, SecuritySettingsDto, CreateSecuritySettingsDto, UpdateSecuritySettingsDto>,
        IGenericService<BlockedIP, BlockedIPDto, CreateBlockedIPDto, UpdateBlockedIPDto>
    {
        Task LogAsync(AuditLog auditLog);
        Task<IReadOnlyList<AuditLogDto>> GetAuditLogsAsync(AuditLogFilterDto filter);
        Task<AuditLogDto> GetAuditLogByIdAsync(int id);
        Task LogEntityChangeAsync<T>(T entity, AuditAction action, string? userId = null, string? oldValues = null, string? newValues = null) where T : class;
    }

    public class AuditService : IAuditService
    {
        private readonly IAsyncRepository<AuditLog> _auditLogRepository;
        private readonly IAsyncRepository<User> _userRepository;
        private readonly IAsyncRepository<Company> _companyRepository;
        private readonly IUnitOfWork _unitOfWork;

        // Repositories for generic services
        private readonly IAsyncRepository<AuditEntry> _auditEntryRepository;
        private readonly IAsyncRepository<AuditConfiguration> _auditConfigurationRepository;
        private readonly IAsyncRepository<AuditReport> _auditReportRepository;
        private readonly IAsyncRepository<AuditReportExecution> _auditReportExecutionRepository;
        private readonly IAsyncRepository<SecurityEvent> _securityEventRepository;
        private readonly IAsyncRepository<SecurityAlertRule> _securityAlertRuleRepository;
        private readonly IAsyncRepository<SecuritySettings> _securitySettingsRepository;
        private readonly IAsyncRepository<BlockedIP> _blockedIPRepository;

        public AuditService(
            IAsyncRepository<AuditLog> auditLogRepository,
            IAsyncRepository<User> userRepository,
            IAsyncRepository<Company> companyRepository,
            IUnitOfWork unitOfWork,
            IAsyncRepository<AuditEntry> auditEntryRepository,
            IAsyncRepository<AuditConfiguration> auditConfigurationRepository,
            IAsyncRepository<AuditReport> auditReportRepository,
            IAsyncRepository<AuditReportExecution> auditReportExecutionRepository,
            IAsyncRepository<SecurityEvent> securityEventRepository,
            IAsyncRepository<SecurityAlertRule> securityAlertRuleRepository,
            IAsyncRepository<SecuritySettings> securitySettingsRepository,
            IAsyncRepository<BlockedIP> blockedIPRepository)
        {
            _auditLogRepository = auditLogRepository;
            _userRepository = userRepository;
            _companyRepository = companyRepository;
            _unitOfWork = unitOfWork;
            _auditEntryRepository = auditEntryRepository;
            _auditConfigurationRepository = auditConfigurationRepository;
            _auditReportRepository = auditReportRepository;
            _auditReportExecutionRepository = auditReportExecutionRepository;
            _securityEventRepository = securityEventRepository;
            _securityAlertRuleRepository = securityAlertRuleRepository;
            _securitySettingsRepository = securitySettingsRepository;
            _blockedIPRepository = blockedIPRepository;
        }

        #region Original IAuditService Methods

        public async Task LogAsync(AuditLog auditLog)
        {
            auditLog.ActionDate = DateTime.UtcNow;
            _auditLogRepository.Add(auditLog);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<AuditLogDto>> GetAuditLogsAsync(AuditLogFilterDto filter)
        {
            var logs = await _auditLogRepository.ListAllAsync();
            var users = await _userRepository.ListAllAsync();
            var companies = await _companyRepository.ListAllAsync();

            var query = logs.AsEnumerable();

            if (filter.UserId.HasValue) query = query.Where(l => l.UserId == filter.UserId);
            if (!string.IsNullOrEmpty(filter.EntityType)) query = query.Where(l => l.EntityType == filter.EntityType);
            if (filter.Action.HasValue) query = query.Where(l => l.Action == filter.Action);
            if (filter.CompanyId.HasValue) query = query.Where(l => l.CompanyId == filter.CompanyId);
            if (filter.StartDate.HasValue) query = query.Where(l => l.ActionDate >= filter.StartDate);
            if (filter.EndDate.HasValue) query = query.Where(l => l.ActionDate <= filter.EndDate);

            return query.OrderByDescending(l => l.ActionDate)
                .Select(log => new AuditLogDto
                {
                    Id = log.Id,
                    UserId = log.UserId,
                    Username = users.FirstOrDefault(u => u.Id == log.UserId)?.Username,
                    EntityType = log.EntityType,
                    EntityId = log.EntityId,
                    Action = log.Action,
                    OldValues = log.OldValues,
                    NewValues = log.NewValues,
                    Changes = log.Changes,
                    CompanyId = log.CompanyId,
                    CompanyName = companies.FirstOrDefault(c => c.Id == log.CompanyId)?.CompanyName,
                    IpAddress = log.IpAddress,
                    UserAgent = log.UserAgent,
                    Description = log.Description,
                    ActionDate = log.ActionDate
                }).ToList();
        }

        public async Task<AuditLogDto> GetAuditLogByIdAsync(int id)
        {
            var log = await _auditLogRepository.GetByIdAsync(id);
            if (log == null) return null!;
            var user = log.UserId.HasValue ? await _userRepository.GetByIdAsync(log.UserId.Value) : null;
            var company = log.CompanyId.HasValue ? await _companyRepository.GetByIdAsync(log.CompanyId.Value) : null;

            return new AuditLogDto
            {
                Id = log.Id,
                UserId = log.UserId,
                Username = user?.Username,
                EntityType = log.EntityType,
                EntityId = log.EntityId,
                Action = log.Action,
                OldValues = log.OldValues,
                NewValues = log.NewValues,
                Changes = log.Changes,
                CompanyId = log.CompanyId,
                CompanyName = company?.CompanyName,
                IpAddress = log.IpAddress,
                UserAgent = log.UserAgent,
                Description = log.Description,
                ActionDate = log.ActionDate
            };
        }

        public async Task LogEntityChangeAsync<T>(T entity, AuditAction action, string? userId = null, string? oldValues = null, string? newValues = null) where T : class
        {
            var auditLog = new AuditLog
            {
                EntityType = typeof(T).Name,
                Action = action,
                OldValues = oldValues,
                NewValues = newValues,
                Description = $"{action} operation on {typeof(T).Name}",
                ActionDate = DateTime.UtcNow
            };

            if (!string.IsNullOrEmpty(userId) && int.TryParse(userId, out int userIdInt))
                auditLog.UserId = userIdInt;

            if (entity is BaseEntity baseEntity)
                auditLog.EntityId = baseEntity.Id;

            await LogAsync(auditLog);
        }

        #endregion

        #region IGenericService Implementations

        // SecurityEvent - This is the most important one for now
        async Task<IReadOnlyList<SecurityEventDto>> IGenericService<SecurityEvent, SecurityEventDto, CreateSecurityEventDto, UpdateSecurityEventDto>.GetAllAsync()
        {
            var events = await _securityEventRepository.ListAllAsync();
            var users = await _userRepository.ListAllAsync();
            var companies = await _companyRepository.ListAllAsync();

            return events.Select(x => new SecurityEventDto
            {
                Id = x.Id,
                EventType = x.EventType,
                Severity = x.Severity,
                UserId = x.UserId,
                UserName = x.UserId.HasValue ? users.FirstOrDefault(u => u.Id == x.UserId.Value)?.Username : null,
                CompanyId = x.CompanyId,
                CompanyName = x.CompanyId.HasValue ? companies.FirstOrDefault(c => c.Id == x.CompanyId.Value)?.CompanyName : null,
                IPAddress = x.IPAddress,
                UserAgent = x.UserAgent,
                SessionId = x.SessionId,
                Description = x.Description,
                Details = x.Details,
                EventTime = x.EventTime,
                Location = x.Location,
                RiskScore = x.RiskScore,
                IsBlocked = x.IsBlocked,
                BlockReason = x.BlockReason,
                AlertSent = x.AlertSent,
                AlertSentTime = x.AlertSentTime,
                ResponseAction = x.ResponseAction,
                CorrelationId = x.CorrelationId,
                RequiresAttention = x.RequiresAttention,
                SeverityText = x.SeverityText,
                IsRecent = x.IsRecent,
                CreatedAt = x.CreatedAt
            }).ToList();
        }

        async Task<SecurityEventDto?> IGenericService<SecurityEvent, SecurityEventDto, CreateSecurityEventDto, UpdateSecurityEventDto>.GetByIdAsync(int id)
        {
            var securityEvent = await _securityEventRepository.GetByIdAsync(id);
            if (securityEvent == null) return null;

            var user = securityEvent.UserId.HasValue ? await _userRepository.GetByIdAsync(securityEvent.UserId.Value) : null;
            var company = securityEvent.CompanyId.HasValue ? await _companyRepository.GetByIdAsync(securityEvent.CompanyId.Value) : null;

            return new SecurityEventDto
            {
                Id = securityEvent.Id,
                EventType = securityEvent.EventType,
                Severity = securityEvent.Severity,
                UserId = securityEvent.UserId,
                UserName = user?.Username,
                CompanyId = securityEvent.CompanyId,
                CompanyName = company?.CompanyName,
                IPAddress = securityEvent.IPAddress,
                UserAgent = securityEvent.UserAgent,
                SessionId = securityEvent.SessionId,
                Description = securityEvent.Description,
                Details = securityEvent.Details,
                EventTime = securityEvent.EventTime,
                Location = securityEvent.Location,
                RiskScore = securityEvent.RiskScore,
                IsBlocked = securityEvent.IsBlocked,
                BlockReason = securityEvent.BlockReason,
                AlertSent = securityEvent.AlertSent,
                AlertSentTime = securityEvent.AlertSentTime,
                ResponseAction = securityEvent.ResponseAction,
                CorrelationId = securityEvent.CorrelationId,
                RequiresAttention = securityEvent.RequiresAttention,
                SeverityText = securityEvent.SeverityText,
                IsRecent = securityEvent.IsRecent,
                CreatedAt = securityEvent.CreatedAt
            };
        }

        async Task<SecurityEventDto> IGenericService<SecurityEvent, SecurityEventDto, CreateSecurityEventDto, UpdateSecurityEventDto>.CreateAsync(CreateSecurityEventDto dto, string createdBy)
        {
            // Parse enums from strings
            var eventType = SecurityEventType.LoginSuccess;
            var severity = SecuritySeverity.Information;

            if (!string.IsNullOrEmpty(dto.EventType) && Enum.TryParse<SecurityEventType>(dto.EventType, out var parsedEventType))
            {
                eventType = parsedEventType;
            }

            if (!string.IsNullOrEmpty(dto.Severity) && Enum.TryParse<SecuritySeverity>(dto.Severity, out var parsedSeverity))
            {
                severity = parsedSeverity;
            }

            var securityEvent = new SecurityEvent
            {
                EventType = eventType,
                Severity = severity,
                UserId = dto.UserId,
                CompanyId = dto.CompanyId,
                IPAddress = dto.IPAddress ?? "Unknown",
                UserAgent = dto.UserAgent,
                SessionId = dto.SessionId,
                Description = dto.Description ?? "Security event",
                Details = dto.Details,
                RiskScore = dto.RiskScore,
                IsBlocked = dto.IsBlocked,
                BlockReason = dto.BlockReason,
                CorrelationId = dto.CorrelationId,
                EventTime = DateTime.UtcNow
            };

            await _securityEventRepository.AddAsync(securityEvent);
            await _unitOfWork.SaveChangesAsync();

            var user = securityEvent.UserId.HasValue ? await _userRepository.GetByIdAsync(securityEvent.UserId.Value) : null;
            var company = securityEvent.CompanyId.HasValue ? await _companyRepository.GetByIdAsync(securityEvent.CompanyId.Value) : null;

            return new SecurityEventDto
            {
                Id = securityEvent.Id,
                EventType = securityEvent.EventType,
                Severity = securityEvent.Severity,
                UserId = securityEvent.UserId,
                UserName = user?.Username,
                CompanyId = securityEvent.CompanyId,
                CompanyName = company?.CompanyName,
                IPAddress = securityEvent.IPAddress,
                UserAgent = securityEvent.UserAgent,
                SessionId = securityEvent.SessionId,
                Description = securityEvent.Description,
                Details = securityEvent.Details,
                EventTime = securityEvent.EventTime,
                Location = securityEvent.Location,
                RiskScore = securityEvent.RiskScore,
                IsBlocked = securityEvent.IsBlocked,
                BlockReason = securityEvent.BlockReason,
                AlertSent = securityEvent.AlertSent,
                AlertSentTime = securityEvent.AlertSentTime,
                ResponseAction = securityEvent.ResponseAction,
                CorrelationId = securityEvent.CorrelationId,
                RequiresAttention = securityEvent.RequiresAttention,
                SeverityText = securityEvent.SeverityText,
                IsRecent = securityEvent.IsRecent,
                CreatedAt = securityEvent.CreatedAt
            };
        }

        async Task IGenericService<SecurityEvent, SecurityEventDto, CreateSecurityEventDto, UpdateSecurityEventDto>.UpdateAsync(int id, UpdateSecurityEventDto dto, string modifiedBy)
        {
            var securityEvent = await _securityEventRepository.GetByIdAsync(id);
            if (securityEvent != null)
            {
                if (dto.Details != null) securityEvent.Details = dto.Details;
                if (dto.RiskScore.HasValue) securityEvent.RiskScore = dto.RiskScore.Value;
                if (dto.IsBlocked.HasValue) securityEvent.IsBlocked = dto.IsBlocked.Value;
                if (dto.BlockReason != null) securityEvent.BlockReason = dto.BlockReason;
                if (dto.AlertSent.HasValue) securityEvent.AlertSent = dto.AlertSent.Value;
                if (dto.ResponseAction != null) securityEvent.ResponseAction = dto.ResponseAction;

                await _securityEventRepository.UpdateAsync(securityEvent);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        async Task IGenericService<SecurityEvent, SecurityEventDto, CreateSecurityEventDto, UpdateSecurityEventDto>.DeleteAsync(int id)
        {
            var securityEvent = await _securityEventRepository.GetByIdAsync(id);
            if (securityEvent != null)
            {
                await _securityEventRepository.DeleteAsync(securityEvent);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        // Placeholder implementations for other services (not crucial for now)
        async Task<IReadOnlyList<AuditEntryDto>> IGenericService<AuditEntry, AuditEntryDto, CreateAuditEntryDto, UpdateAuditEntryDto>.GetAllAsync() => new List<AuditEntryDto>();
        async Task<AuditEntryDto?> IGenericService<AuditEntry, AuditEntryDto, CreateAuditEntryDto, UpdateAuditEntryDto>.GetByIdAsync(int id) => null;
        async Task<AuditEntryDto> IGenericService<AuditEntry, AuditEntryDto, CreateAuditEntryDto, UpdateAuditEntryDto>.CreateAsync(CreateAuditEntryDto dto, string createdBy) => new AuditEntryDto();
        async Task IGenericService<AuditEntry, AuditEntryDto, CreateAuditEntryDto, UpdateAuditEntryDto>.UpdateAsync(int id, UpdateAuditEntryDto dto, string modifiedBy) { }
        async Task IGenericService<AuditEntry, AuditEntryDto, CreateAuditEntryDto, UpdateAuditEntryDto>.DeleteAsync(int id) { }

        async Task<IReadOnlyList<AuditConfigurationDto>> IGenericService<AuditConfiguration, AuditConfigurationDto, CreateAuditConfigurationDto, UpdateAuditConfigurationDto>.GetAllAsync() => new List<AuditConfigurationDto>();
        async Task<AuditConfigurationDto?> IGenericService<AuditConfiguration, AuditConfigurationDto, CreateAuditConfigurationDto, UpdateAuditConfigurationDto>.GetByIdAsync(int id) => null;
        async Task<AuditConfigurationDto> IGenericService<AuditConfiguration, AuditConfigurationDto, CreateAuditConfigurationDto, UpdateAuditConfigurationDto>.CreateAsync(CreateAuditConfigurationDto dto, string createdBy) => new AuditConfigurationDto();
        async Task IGenericService<AuditConfiguration, AuditConfigurationDto, CreateAuditConfigurationDto, UpdateAuditConfigurationDto>.UpdateAsync(int id, UpdateAuditConfigurationDto dto, string modifiedBy) { }
        async Task IGenericService<AuditConfiguration, AuditConfigurationDto, CreateAuditConfigurationDto, UpdateAuditConfigurationDto>.DeleteAsync(int id) { }

        async Task<IReadOnlyList<AuditReportDto>> IGenericService<AuditReport, AuditReportDto, CreateAuditReportDto, UpdateAuditReportDto>.GetAllAsync() => new List<AuditReportDto>();
        async Task<AuditReportDto?> IGenericService<AuditReport, AuditReportDto, CreateAuditReportDto, UpdateAuditReportDto>.GetByIdAsync(int id) => null;
        async Task<AuditReportDto> IGenericService<AuditReport, AuditReportDto, CreateAuditReportDto, UpdateAuditReportDto>.CreateAsync(CreateAuditReportDto dto, string createdBy) => new AuditReportDto();
        async Task IGenericService<AuditReport, AuditReportDto, CreateAuditReportDto, UpdateAuditReportDto>.UpdateAsync(int id, UpdateAuditReportDto dto, string modifiedBy) { }
        async Task IGenericService<AuditReport, AuditReportDto, CreateAuditReportDto, UpdateAuditReportDto>.DeleteAsync(int id) { }

        async Task<IReadOnlyList<AuditReportExecutionDto>> IGenericService<AuditReportExecution, AuditReportExecutionDto, CreateAuditReportExecutionDto, UpdateAuditReportExecutionDto>.GetAllAsync() => new List<AuditReportExecutionDto>();
        async Task<AuditReportExecutionDto?> IGenericService<AuditReportExecution, AuditReportExecutionDto, CreateAuditReportExecutionDto, UpdateAuditReportExecutionDto>.GetByIdAsync(int id) => null;
        async Task<AuditReportExecutionDto> IGenericService<AuditReportExecution, AuditReportExecutionDto, CreateAuditReportExecutionDto, UpdateAuditReportExecutionDto>.CreateAsync(CreateAuditReportExecutionDto dto, string createdBy) => new AuditReportExecutionDto();
        async Task IGenericService<AuditReportExecution, AuditReportExecutionDto, CreateAuditReportExecutionDto, UpdateAuditReportExecutionDto>.UpdateAsync(int id, UpdateAuditReportExecutionDto dto, string modifiedBy) { }
        async Task IGenericService<AuditReportExecution, AuditReportExecutionDto, CreateAuditReportExecutionDto, UpdateAuditReportExecutionDto>.DeleteAsync(int id) { }

        async Task<IReadOnlyList<SecurityAlertRuleDto>> IGenericService<SecurityAlertRule, SecurityAlertRuleDto, CreateSecurityAlertRuleDto, UpdateSecurityAlertRuleDto>.GetAllAsync() => new List<SecurityAlertRuleDto>();
        async Task<SecurityAlertRuleDto?> IGenericService<SecurityAlertRule, SecurityAlertRuleDto, CreateSecurityAlertRuleDto, UpdateSecurityAlertRuleDto>.GetByIdAsync(int id) => null;
        async Task<SecurityAlertRuleDto> IGenericService<SecurityAlertRule, SecurityAlertRuleDto, CreateSecurityAlertRuleDto, UpdateSecurityAlertRuleDto>.CreateAsync(CreateSecurityAlertRuleDto dto, string createdBy) => new SecurityAlertRuleDto();
        async Task IGenericService<SecurityAlertRule, SecurityAlertRuleDto, CreateSecurityAlertRuleDto, UpdateSecurityAlertRuleDto>.UpdateAsync(int id, UpdateSecurityAlertRuleDto dto, string modifiedBy) { }
        async Task IGenericService<SecurityAlertRule, SecurityAlertRuleDto, CreateSecurityAlertRuleDto, UpdateSecurityAlertRuleDto>.DeleteAsync(int id) { }

        async Task<IReadOnlyList<SecuritySettingsDto>> IGenericService<SecuritySettings, SecuritySettingsDto, CreateSecuritySettingsDto, UpdateSecuritySettingsDto>.GetAllAsync() => new List<SecuritySettingsDto>();
        async Task<SecuritySettingsDto?> IGenericService<SecuritySettings, SecuritySettingsDto, CreateSecuritySettingsDto, UpdateSecuritySettingsDto>.GetByIdAsync(int id) => null;
        async Task<SecuritySettingsDto> IGenericService<SecuritySettings, SecuritySettingsDto, CreateSecuritySettingsDto, UpdateSecuritySettingsDto>.CreateAsync(CreateSecuritySettingsDto dto, string createdBy) => new SecuritySettingsDto();
        async Task IGenericService<SecuritySettings, SecuritySettingsDto, CreateSecuritySettingsDto, UpdateSecuritySettingsDto>.UpdateAsync(int id, UpdateSecuritySettingsDto dto, string modifiedBy) { }
        async Task IGenericService<SecuritySettings, SecuritySettingsDto, CreateSecuritySettingsDto, UpdateSecuritySettingsDto>.DeleteAsync(int id) { }

        async Task<IReadOnlyList<BlockedIPDto>> IGenericService<BlockedIP, BlockedIPDto, CreateBlockedIPDto, UpdateBlockedIPDto>.GetAllAsync() => new List<BlockedIPDto>();
        async Task<BlockedIPDto?> IGenericService<BlockedIP, BlockedIPDto, CreateBlockedIPDto, UpdateBlockedIPDto>.GetByIdAsync(int id) => null;
        async Task<BlockedIPDto> IGenericService<BlockedIP, BlockedIPDto, CreateBlockedIPDto, UpdateBlockedIPDto>.CreateAsync(CreateBlockedIPDto dto, string createdBy) => new BlockedIPDto();
        async Task IGenericService<BlockedIP, BlockedIPDto, CreateBlockedIPDto, UpdateBlockedIPDto>.UpdateAsync(int id, UpdateBlockedIPDto dto, string modifiedBy) { }
        async Task IGenericService<BlockedIP, BlockedIPDto, CreateBlockedIPDto, UpdateBlockedIPDto>.DeleteAsync(int id) { }

        #endregion
    }
}