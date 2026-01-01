using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeeAttendanceController : BaseController<EmployeeAttendance, EmployeeAttendanceDto, CreateEmployeeAttendanceDto, UpdateEmployeeAttendanceDto>
    {
        private readonly IGenericService<EmployeeAttendance, EmployeeAttendanceDto, CreateEmployeeAttendanceDto, UpdateEmployeeAttendanceDto> _attendanceService;

        public EmployeeAttendanceController(
            IGenericService<EmployeeAttendance, EmployeeAttendanceDto, CreateEmployeeAttendanceDto, UpdateEmployeeAttendanceDto> attendanceService)
            : base(attendanceService)
        {
            _attendanceService = attendanceService;
        }

        [HttpPost("checkin/{employeeId}")]
        public async Task<ActionResult<EmployeeAttendanceDto>> CheckIn(int employeeId)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";

                var checkInDto = new CreateEmployeeAttendanceDto
                {
                    EmployeeId = employeeId,
                    CheckInTime = DateTime.UtcNow,
                    AttendanceType = "Regular"
                };

                var result = await _attendanceService.CreateAsync(checkInDto, userId);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("checkout/{attendanceId}")]
        public async Task<ActionResult<EmployeeAttendanceDto>> CheckOut(int attendanceId)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";

                // Get existing attendance record
                var existingAttendance = await _attendanceService.GetByIdAsync(attendanceId);
                if (existingAttendance == null)
                    return NotFound("Attendance record not found");

                var updateDto = new UpdateEmployeeAttendanceDto
                {
                    CheckOutTime = DateTime.UtcNow
                };

                await _attendanceService.UpdateAsync(attendanceId, updateDto, userId);
                return Ok();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult<IReadOnlyList<EmployeeAttendanceDto>>> GetEmployeeAttendance(int employeeId, DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                var attendances = await _attendanceService.GetAllAsync();
                var filteredAttendances = attendances.Where(a => a.EmployeeId == employeeId);

                if (startDate.HasValue)
                    filteredAttendances = filteredAttendances.Where(a => a.AttendanceDate >= startDate.Value);

                if (endDate.HasValue)
                    filteredAttendances = filteredAttendances.Where(a => a.AttendanceDate <= endDate.Value);

                return Ok(filteredAttendances.ToList());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("monthly-report/{employeeId}/{year}/{month}")]
        public async Task<ActionResult<EmployeeAttendanceReportDto>> GetMonthlyReport(int employeeId, int year, int month)
        {
            try
            {
                var attendances = await _attendanceService.GetAllAsync();
                var monthlyAttendances = attendances.Where(a =>
                    a.EmployeeId == employeeId &&
                    a.AttendanceDate.Year == year &&
                    a.AttendanceDate.Month == month).ToList();

                var report = new EmployeeAttendanceReportDto
                {
                    EmployeeId = employeeId,
                    Year = year,
                    Month = month,
                    TotalDays = DateTime.DaysInMonth(year, month),
                    PresentDays = monthlyAttendances.Count(a => a.IsPresent),
                    LateDays = monthlyAttendances.Count(a => a.IsLate),
                    EarlyDepartureDays = monthlyAttendances.Count(a => a.IsEarlyDeparture),
                    TotalWorkingHours = monthlyAttendances.Where(a => a.IsPresent).Sum(a => a.WorkingHours)
                };

                return Ok(report);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
