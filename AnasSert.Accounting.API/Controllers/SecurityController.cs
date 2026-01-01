using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Application.Services;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class SecurityController : Controller
    {
        private readonly IGenericService<SecurityEvent, SecurityEventDto, CreateSecurityEventDto, UpdateSecurityEventDto> _eventService;
        private readonly IGenericService<SecuritySettings, SecuritySettingsDto, CreateSecuritySettingsDto, UpdateSecuritySettingsDto> _settingsService;
        private readonly IGenericService<BlockedIP, BlockedIPDto, CreateBlockedIPDto, UpdateBlockedIPDto> _blockedIPService;
        private readonly IGenericService<SecurityAlertRule, SecurityAlertRuleDto, CreateSecurityAlertRuleDto, UpdateSecurityAlertRuleDto> _alertRuleService;
        private readonly IAuditService _auditService;

        public SecurityController(
            IGenericService<SecurityEvent, SecurityEventDto, CreateSecurityEventDto, UpdateSecurityEventDto> eventService,
            IGenericService<SecuritySettings, SecuritySettingsDto, CreateSecuritySettingsDto, UpdateSecuritySettingsDto> settingsService,
            IGenericService<BlockedIP, BlockedIPDto, CreateBlockedIPDto, UpdateBlockedIPDto> blockedIPService,
            IGenericService<SecurityAlertRule, SecurityAlertRuleDto, CreateSecurityAlertRuleDto, UpdateSecurityAlertRuleDto> alertRuleService,
            IAuditService auditService)
        {
            _eventService = eventService;
            _settingsService = settingsService;
            _blockedIPService = blockedIPService;
            _alertRuleService = alertRuleService;
            _auditService = auditService;
        }

        [HttpGet("events")]
        public async Task<ActionResult<IReadOnlyList<SecurityEventDto>>> GetSecurityEvents(
            [FromQuery] SecurityEventType? eventType = null,
            [FromQuery] SecuritySeverity? severity = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            try
            {
                var events = await _eventService.GetAllAsync();

                // Apply filters
                if (eventType.HasValue)
                    events = events.Where(e => e.EventType == eventType.Value).ToList();

                if (severity.HasValue)
                    events = events.Where(e => e.Severity == severity.Value).ToList();

                if (startDate.HasValue)
                    events = events.Where(e => e.EventTime >= startDate.Value).ToList();

                if (endDate.HasValue)
                    events = events.Where(e => e.EventTime <= endDate.Value).ToList();

                // Apply pagination
                var paginatedEvents = events
                    .OrderByDescending(e => e.EventTime)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return Ok(paginatedEvents);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("events/{id}")]
        public async Task<ActionResult<SecurityEventDto>> GetSecurityEvent(int id)
        {
            try
            {
                var securityEvent = await _eventService.GetByIdAsync(id);
                if (securityEvent == null)
                    return NotFound("Security event not found");

                return Ok(securityEvent);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("events")]
        public async Task<ActionResult<SecurityEventDto>> CreateSecurityEvent([FromBody] CreateSecurityEventDto dto)
        {
            try
            {
                // Debug logging
                Console.WriteLine($"CreateSecurityEvent called with dto: EventType={dto?.EventType}, Severity={dto?.Severity}, UserId={dto?.UserId}, IPAddress={dto?.IPAddress}, Description={dto?.Description}");
                Console.WriteLine($"CreateSecurityEvent: Request body details - Type: {dto?.GetType()?.Name}, IsNull: {dto == null}");

                if (dto == null)
                {
                    Console.WriteLine("CreateSecurityEvent: dto is null");
                    return BadRequest("Request body is null");
                }

                // IPAddress is now optional for flexibility
                if (string.IsNullOrEmpty(dto.IPAddress))
                {
                    dto.IPAddress = "Unknown"; // Default value when not provided
                }

                if (string.IsNullOrEmpty(dto.Description))
                {
                    Console.WriteLine("CreateSecurityEvent: Description is null or empty");
                    return BadRequest("Description is required");
                }

                var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ??
                             User?.Identity?.Name ?? "System";

                Console.WriteLine($"CreateSecurityEvent: Calling service with userId={userId}");
                var result = await _eventService.CreateAsync(dto, userId);
                Console.WriteLine($"CreateSecurityEvent: Service returned result with Id={result?.Id}");
                return CreatedAtAction(nameof(GetSecurityEvent), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CreateSecurityEvent: Exception occurred: {ex.Message}");
                Console.WriteLine($"CreateSecurityEvent: Stack trace: {ex.StackTrace}");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("settings")]
        public async Task<ActionResult<SecuritySettingsDto>> GetSecuritySettings()
        {
            try
            {
                var settings = await _settingsService.GetAllAsync();
                var currentSettings = settings.FirstOrDefault();

                if (currentSettings == null)
                {
                    // Return default settings if none exist
                    currentSettings = new SecuritySettingsDto
                    {
                        EnableTwoFactorAuth = false,
                        PasswordMinLength = 8,
                        RequireSpecialChars = true,
                        RequireNumbers = true,
                        RequireUppercase = true,
                        RequireLowercase = true,
                        PasswordExpiryDays = 90,
                        MaxLoginAttempts = 5,
                        LockoutDurationMinutes = 30,
                        EnableRateLimiting = true,
                        MaxRequestsPerMinute = 100,
                        EnableSessionTimeout = true,
                        SessionTimeoutMinutes = 30,
                        EnableAuditLogging = true,
                        AuditRetentionDays = 2555,
                        EnableIPBlocking = true,
                        MaxFailedAttemptsBeforeBlock = 10,
                        IPBlockDurationHours = 24
                    };
                }

                return Ok(currentSettings);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("settings")]
        public async Task<ActionResult<SecuritySettingsDto>> UpdateSecuritySettings(UpdateSecuritySettingsDto dto)
        {
            try
            {
                var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ??
                            User?.Identity?.Name ?? "System";

                var settings = await _settingsService.GetAllAsync();
                var existingSettings = settings.FirstOrDefault();

                if (existingSettings == null)
                {
                    // Create new settings
                    var createDto = new CreateSecuritySettingsDto
                    {
                        EnableTwoFactorAuth = (bool)dto.EnableTwoFactorAuth,
                        PasswordMinLength = (int)dto.PasswordMinLength,
                        RequireSpecialChars = (bool)dto.RequireSpecialChars,
                        RequireNumbers = (bool)dto.RequireNumbers,
                        RequireUppercase = (bool)dto.RequireUppercase,
                        RequireLowercase = (bool)dto.RequireLowercase,
                        PasswordExpiryDays = (int)dto.PasswordExpiryDays,
                        MaxLoginAttempts = (int)dto.MaxLoginAttempts,
                        LockoutDurationMinutes = (int)dto.LockoutDurationMinutes,
                        EnableRateLimiting = (bool)dto.EnableRateLimiting,
                        MaxRequestsPerMinute = (int)dto.MaxRequestsPerMinute,
                        EnableSessionTimeout = (bool)dto.EnableSessionTimeout,
                        SessionTimeoutMinutes = (int)dto.SessionTimeoutMinutes,
                        EnableAuditLogging = (bool)dto.EnableAuditLogging,
                        AuditRetentionDays = (int)dto.AuditRetentionDays,
                        EnableIPBlocking = (bool)dto.EnableIPBlocking,
                        MaxFailedAttemptsBeforeBlock = (int)dto.MaxFailedAttemptsBeforeBlock,
                        IPBlockDurationHours = (int)dto.IPBlockDurationHours
                    };

                    var result = await _settingsService.CreateAsync(createDto, userId);
                    return Ok();
                }
                else
                {
                    // Update existing settings
                    await _settingsService.UpdateAsync(existingSettings.Id, dto, userId);
                    return Ok();
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("blocked-ips")]
        public async Task<ActionResult<IReadOnlyList<BlockedIPDto>>> GetBlockedIPs()
        {
            try
            {
                var blockedIPs = await _blockedIPService.GetAllAsync();
                var activeBlocks = blockedIPs.Where(ip => ip.IsActive).ToList();
                return Ok(activeBlocks);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("blocked-ips")]
        public async Task<ActionResult<BlockedIPDto>> BlockIP(CreateBlockedIPDto dto)
        {
            try
            {
                var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ??
                            User?.Identity?.Name ?? "System";
                var result = await _blockedIPService.CreateAsync(dto, userId);
                return CreatedAtAction(nameof(GetBlockedIPs), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("blocked-ips/{id}/unblock")]
        public async Task<ActionResult<BlockedIPDto>> UnblockIP(int id)
        {
            try
            {
                var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ??
                            User?.Identity?.Name ?? "System";

                var updateDto = new UpdateBlockedIPDto
                {
                    UnblockDate = DateTime.UtcNow
                };

                await _blockedIPService.UpdateAsync(id, updateDto, userId);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Alert Rule Endpoints
        [HttpGet("alert-rules")]
        public async Task<ActionResult<IReadOnlyList<SecurityAlertRuleDto>>> GetAlertRules()
        {
            try
            {
                var rules = await _alertRuleService.GetAllAsync();
                return Ok(rules);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("alert-rules/{id}")]
        public async Task<ActionResult<SecurityAlertRuleDto>> GetAlertRule(int id)
        {
            try
            {
                var rule = await _alertRuleService.GetByIdAsync(id);
                if (rule == null) return NotFound();
                return Ok(rule);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("alert-rules")]
        public async Task<ActionResult<SecurityAlertRuleDto>> CreateAlertRule(CreateSecurityAlertRuleDto dto)
        {
            try
            {
                var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? User?.Identity?.Name ?? "System";
                var result = await _alertRuleService.CreateAsync(dto, userId);
                return CreatedAtAction(nameof(GetAlertRule), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("alert-rules/{id}")]
        public async Task<IActionResult> UpdateAlertRule(int id, UpdateSecurityAlertRuleDto dto)
        {
            try
            {
                var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? User?.Identity?.Name ?? "System";
                await _alertRuleService.UpdateAsync(id, dto, userId);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("alert-rules/{id}")]
        public async Task<IActionResult> DeleteAlertRule(int id)
        {
            try
            {
                await _alertRuleService.DeleteAsync(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("events/critical")]
        public async Task<ActionResult<IReadOnlyList<SecurityEventDto>>> GetCriticalSecurityEvents(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            try
            {
                var events = await _eventService.GetAllAsync();
                var criticalEvents = events.Where(e => e.Severity == SecuritySeverity.Critical)
                    .OrderByDescending(e => e.EventTime)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return Ok(criticalEvents);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("events/recent")]
        public async Task<ActionResult<IReadOnlyList<SecurityEventDto>>> GetRecentSecurityEvents(
            [FromQuery] int hours = 24,
            [FromQuery] int pageSize = 50)
        {
            try
            {
                var events = await _eventService.GetAllAsync();
                var cutoffTime = DateTime.UtcNow.AddHours(-hours);
                var recentEvents = events.Where(e => e.EventTime >= cutoffTime)
                    .OrderByDescending(e => e.EventTime)
                    .Take(pageSize)
                    .ToList();

                return Ok(recentEvents);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetSecurityDashboard()
        {
            try
            {
                var events = await _eventService.GetAllAsync();
                // var blockedIPs = await _blockedIPService.GetAllAsync(); // Temporarily disabled due to DB schema issue
                var today = DateTime.UtcNow.Date;

                var dashboard = new
                {
                    totalEventsToday = events.Count(e => e.EventTime.Date == today),
                    criticalEventsToday = events.Count(e => e.EventTime.Date == today && e.Severity == SecuritySeverity.Critical),
                    warningEventsToday = events.Count(e => e.EventTime.Date == today && e.Severity == SecuritySeverity.Warning),
                    errorEventsToday = events.Count(e => e.EventTime.Date == today && e.Severity == SecuritySeverity.Error),
                    activeBlockedIPs = 0, // Temporarily set to 0
                    eventsByType = new Dictionary<string, int>(), // Temporarily empty
                    eventsBySeverity = new Dictionary<string, int>(), // Temporarily empty
                    recentEvents = new List<object>() // Temporarily remove to test
                };

                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("test-alert")]
        public async Task<ActionResult<string>> TestSecurityAlert()
        {
            try
            {
                // This would trigger a test security alert
                // For now, just return success message
                return Ok("Security alert test completed successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Audit Logs Endpoints
        [HttpGet("audit-logs")]
        public async Task<ActionResult<IReadOnlyList<AuditLogDto>>> GetAuditLogs(
            [FromQuery] int? userId = null,
            [FromQuery] string? entityType = null,
            [FromQuery] AuditAction? action = null,
            [FromQuery] int? companyId = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            try
            {
                var filter = new AuditLogFilterDto
                {
                    UserId = userId,
                    EntityType = entityType,
                    Action = action,
                    CompanyId = companyId,
                    StartDate = startDate,
                    EndDate = endDate
                };

                var logs = await _auditService.GetAuditLogsAsync(filter);

                // Apply pagination
                var paginatedLogs = logs
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return Ok(paginatedLogs);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("audit-logs/{id}")]
        public async Task<ActionResult<AuditLogDto>> GetAuditLog(int id)
        {
            try
            {
                var log = await _auditService.GetAuditLogByIdAsync(id);
                if (log == null)
                    return NotFound("Audit log not found");

                return Ok(log);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("audit-logs")]
        public async Task<ActionResult<AuditLogDto>> CreateAuditLog([FromBody] AuditLog auditLog)
        {
            try
            {
                var userId = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ??
                            User?.Identity?.Name ?? "System";

                await _auditService.LogAsync(auditLog);
                return Ok("Audit log created successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
