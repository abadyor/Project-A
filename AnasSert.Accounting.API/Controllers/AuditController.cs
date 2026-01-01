using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Application.Services;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AuditController : ControllerBase
    {
        private readonly IGenericService<AuditEntry, AuditEntryDto, CreateAuditEntryDto, UpdateAuditEntryDto> _auditService;
        private readonly IGenericService<AuditReport, AuditReportDto, CreateAuditReportDto, UpdateAuditReportDto> _reportService;
        private readonly IAuditService _auditLogService;

        public AuditController(
            IGenericService<AuditEntry, AuditEntryDto, CreateAuditEntryDto, UpdateAuditEntryDto> auditService,
            IGenericService<AuditReport, AuditReportDto, CreateAuditReportDto, UpdateAuditReportDto> reportService,
            IAuditService auditLogService)
        {
            _auditService = auditService;
            _reportService = reportService;
            _auditLogService = auditLogService;
        }

        [HttpGet("entries")]
        public async Task<ActionResult<IReadOnlyList<AuditEntryDto>>> GetAuditEntries(
            [FromQuery] string? tableName = null,
            [FromQuery] string? userId = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            try
            {
                var entries = await _auditService.GetAllAsync();

                // Apply filters
                if (!string.IsNullOrEmpty(tableName))
                    entries = entries.Where(e => e.TableName.Contains(tableName)).ToList();

                if (!string.IsNullOrEmpty(userId))
                    entries = entries.Where(e => e.UserId == userId).ToList();

                if (startDate.HasValue)
                    entries = entries.Where(e => e.Timestamp >= startDate.Value).ToList();

                if (endDate.HasValue)
                    entries = entries.Where(e => e.Timestamp <= endDate.Value).ToList();

                // Apply pagination
                var paginatedEntries = entries
                    .OrderByDescending(e => e.Timestamp)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return Ok(paginatedEntries);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("entries/{id}")]
        public async Task<ActionResult<AuditEntryDto>> GetAuditEntry(int id)
        {
            try
            {
                var entry = await _auditService.GetByIdAsync(id);
                if (entry == null)
                    return NotFound("Audit entry not found");

                return Ok(entry);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("user-activity/{userId}")]
        public async Task<ActionResult<IReadOnlyList<AuditEntryDto>>> GetUserActivity(
            string userId,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var entries = await _auditService.GetAllAsync();
                var userActivity = entries.Where(e => e.UserId == userId);

                if (startDate.HasValue)
                    userActivity = userActivity.Where(e => e.Timestamp >= startDate.Value);

                if (endDate.HasValue)
                    userActivity = userActivity.Where(e => e.Timestamp <= endDate.Value);

                return Ok(userActivity.OrderByDescending(e => e.Timestamp).ToList());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("table-changes/{tableName}")]
        public async Task<ActionResult<IReadOnlyList<AuditEntryDto>>> GetTableChanges(
            string tableName,
            [FromQuery] string? recordId = null)
        {
            try
            {
                var entries = await _auditService.GetAllAsync();
                var tableChanges = entries.Where(e => e.TableName == tableName);

                if (!string.IsNullOrEmpty(recordId))
                    tableChanges = tableChanges.Where(e => e.RecordId == recordId);

                return Ok(tableChanges.OrderByDescending(e => e.Timestamp).ToList());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("reports")]
        public async Task<ActionResult<IReadOnlyList<AuditReportDto>>> GetAuditReports()
        {
            try
            {
                var reports = await _reportService.GetAllAsync();
                return Ok(reports);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("reports")]
        public async Task<ActionResult<AuditReportDto>> CreateAuditReport(CreateAuditReportDto dto)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ??
                            User.Identity?.Name ?? "System";
                var result = await _reportService.CreateAsync(dto, userId);
                return CreatedAtAction(nameof(GetAuditReports), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("reports/{reportId}/execute")]
        public async Task<ActionResult<AuditReportExecutionResultDto>> ExecuteAuditReport(int reportId, [FromBody] ExecuteReportDto parameters)
        {
            try
            {
                // This would execute the audit report with given parameters
                // For now, returning a mock result
                var result = new AuditReportExecutionResultDto
                {
                    ReportId = reportId,
                    ExecutionTime = DateTime.UtcNow,
                    RecordsFound = 150,
                    Status = "Completed",
                    Results = new List<Dictionary<string, object>>()
                    // Would contain actual report data
                };

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("summary")]
        public async Task<ActionResult<AuditSummaryDto>> GetAuditSummary([FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var entries = await _auditService.GetAllAsync();

                if (startDate.HasValue)
                    entries = entries.Where(e => e.Timestamp >= startDate.Value).ToList();

                if (endDate.HasValue)
                    entries = entries.Where(e => e.Timestamp <= endDate.Value).ToList();

                var summary = new AuditSummaryDto
                {
                    TotalEntries = entries.Count,
                    EntriesByAction = entries.GroupBy(e => e.Action)
                        .ToDictionary(g => g.Key, g => g.Count()),
                    EntriesBySeverity = entries.GroupBy(e => e.Severity)
                        .ToDictionary(g => g.Key, g => g.Count()),
                    TopUsers = entries.GroupBy(e => e.UserId)
                        .OrderByDescending(g => g.Count())
                        .Take(10)
                        .ToDictionary(g => g.Key ?? "Unknown", g => g.Count()),
                    TopTables = entries.GroupBy(e => e.TableName)
                        .OrderByDescending(g => g.Count())
                        .Take(10)
                        .ToDictionary(g => g.Key, g => g.Count()),
                    DateRange = new DateRangeDto
                    {
                        StartDate = startDate ?? entries.Min(e => e.Timestamp),
                        EndDate = endDate ?? entries.Max(e => e.Timestamp)
                    }
                };

                return Ok(summary);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Audit Logs endpoints
        [HttpGet("logs")]
        public async Task<ActionResult<IReadOnlyList<AuditLogDto>>> GetAuditLogs([FromQuery] AuditLogFilterDto filter)
        {
            try
            {
                var logs = await _auditLogService.GetAuditLogsAsync(filter);
                return Ok(logs);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("logs/{id}")]
        public async Task<ActionResult<AuditLogDto>> GetAuditLog(int id)
        {
            try
            {
                var log = await _auditLogService.GetAuditLogByIdAsync(id);
                if (log == null)
                    return NotFound("Audit log not found");

                return Ok(log);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}