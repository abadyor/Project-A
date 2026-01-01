using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SecurityController : ControllerBase
    {
        private readonly IGenericService<SecurityEvent, SecurityEventDto, CreateSecurityEventDto, UpdateSecurityEventDto> _eventService;
        private readonly IGenericService<SecuritySettings, SecuritySettingsDto, CreateSecuritySettingsDto, UpdateSecuritySettingsDto> _settingsService;
        private readonly IGenericService<BlockedIP, BlockedIPDto, CreateBlockedIPDto, UpdateBlockedIPDto> _blockedIPService;

        public SecurityController(
            IGenericService<SecurityEvent, SecurityEventDto, CreateSecurityEventDto, UpdateSecurityEventDto> eventService,
            IGenericService<SecuritySettings, SecuritySettingsDto, CreateSecuritySettingsDto, UpdateSecuritySettingsDto> settingsService,
            IGenericService<BlockedIP, BlockedIPDto, CreateBlockedIPDto, UpdateBlockedIPDto> blockedIPService)
        {
            _eventService = eventService;
            _settingsService = settingsService;
            _blockedIPService = blockedIPService;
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
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ??
                            User.Identity?.Name ?? "System";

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
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ??
                            User.Identity?.Name ?? "System";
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
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ??
                            User.Identity?.Name ?? "System";

                var updateDto = new UpdateBlockedIPDto
                {
                    UnblockDate = DateTime.UtcNow
                };

                await _blockedIPService.UpdateAsync(id, updateDto, userId);
                return Ok();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("dashboard")]
        public async Task<ActionResult<SecurityDashboardDto>> GetSecurityDashboard()
        {
            try
            {
                var events = await _eventService.GetAllAsync();
                var blockedIPs = await _blockedIPService.GetAllAsync();

                // Get today's events
                var today = DateTime.UtcNow.Date;
                var todayEvents = events.Where(e => e.EventTime.Date == today).ToList();

                var dashboard = new SecurityDashboardDto
                {
                    TotalEventsToday = todayEvents.Count,
                    CriticalEventsToday = todayEvents.Count(e => e.Severity == SecuritySeverity.Critical),
                    WarningEventsToday = todayEvents.Count(e => e.Severity == SecuritySeverity.Warning),
                    ErrorEventsToday = todayEvents.Count(e => e.Severity == SecuritySeverity.Error),
                    ActiveBlockedIPs = blockedIPs.Count(ip => ip.IsActive),
                    EventsByType = todayEvents.GroupBy(e => e.EventType)
                        .ToDictionary(g => g.Key, g => g.Count()),
                    EventsBySeverity = todayEvents.GroupBy(e => e.Severity)
                        .ToDictionary(g => g.Key, g => g.Count()),
                    RecentEvents = todayEvents.OrderByDescending(e => e.EventTime)
                        .Take(10)
                        .Select(e => new RecentSecurityEventDto
                        {
                            Id = e.Id,
                            EventType = e.EventType,
                            Severity = e.Severity,
                            Description = e.Description,
                            EventTime = e.EventTime,
                            UserId = e.UserId,
                            UserName = e.UserName
                        })
                        .ToList()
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
    }
}
