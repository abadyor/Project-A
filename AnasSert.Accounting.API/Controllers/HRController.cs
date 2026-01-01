using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class HRController : ControllerBase
    {
        private readonly IHRService _hrService;

        public HRController(IHRService hrService)
        {
            _hrService = hrService;
        }

        #region Employee Attendance Endpoints

        [HttpGet("attendance")]
        public async Task<ActionResult<IReadOnlyList<EmployeeAttendanceDto>>> GetAllAttendances()
        {
            var attendances = await _hrService.GetAllAttendancesAsync();
            return Ok(attendances);
        }

        [HttpGet("attendance/{id}")]
        public async Task<ActionResult<EmployeeAttendanceDto>> GetAttendanceById(int id)
        {
            var attendance = await _hrService.GetAttendanceByIdAsync(id);
            if (attendance == null)
                return NotFound();

            return Ok(attendance);
        }

        [HttpGet("employees/{employeeId}/attendance")]
        public async Task<ActionResult<IReadOnlyList<EmployeeAttendanceDto>>> GetAttendancesByEmployee(int employeeId)
        {
            var attendances = await _hrService.GetAttendancesByEmployeeAsync(employeeId);
            return Ok(attendances);
        }

        [HttpGet("attendance/date-range")]
        public async Task<ActionResult<IReadOnlyList<EmployeeAttendanceDto>>> GetAttendancesByDateRange(
            [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var attendances = await _hrService.GetAttendancesByDateRangeAsync(startDate, endDate);
            return Ok(attendances);
        }

        [HttpPost("attendance")]
        public async Task<ActionResult<EmployeeAttendanceDto>> CreateAttendance(CreateEmployeeAttendanceDto dto)
        {
            var attendance = await _hrService.CreateAttendanceAsync(dto);
            return CreatedAtAction(nameof(GetAttendanceById), new { id = attendance.Id }, attendance);
        }

        [HttpPut("attendance/{id}")]
        public async Task<IActionResult> UpdateAttendance(int id, UpdateEmployeeAttendanceDto dto)
        {
            await _hrService.UpdateAttendanceAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("attendance/{id}")]
        public async Task<IActionResult> DeleteAttendance(int id)
        {
            await _hrService.DeleteAttendanceAsync(id);
            return NoContent();
        }

        #endregion

        #region Leave Request Endpoints

        [HttpGet("leave-requests")]
        public async Task<ActionResult<IReadOnlyList<LeaveRequestDto>>> GetAllLeaveRequests()
        {
            var leaveRequests = await _hrService.GetAllLeaveRequestsAsync();
            return Ok(leaveRequests);
        }

        [HttpGet("leave-requests/{id}")]
        public async Task<ActionResult<LeaveRequestDto>> GetLeaveRequestById(int id)
        {
            var leaveRequest = await _hrService.GetLeaveRequestByIdAsync(id);
            if (leaveRequest == null)
                return NotFound();

            return Ok(leaveRequest);
        }

        [HttpGet("employees/{employeeId}/leave-requests")]
        public async Task<ActionResult<IReadOnlyList<LeaveRequestDto>>> GetLeaveRequestsByEmployee(int employeeId)
        {
            var leaveRequests = await _hrService.GetLeaveRequestsByEmployeeAsync(employeeId);
            return Ok(leaveRequests);
        }

        [HttpGet("leave-requests/pending")]
        public async Task<ActionResult<IReadOnlyList<LeaveRequestDto>>> GetPendingLeaveRequests()
        {
            var leaveRequests = await _hrService.GetPendingLeaveRequestsAsync();
            return Ok(leaveRequests);
        }

        [HttpPost("leave-requests")]
        public async Task<ActionResult<LeaveRequestDto>> CreateLeaveRequest(CreateLeaveRequestDto dto)
        {
            var leaveRequest = await _hrService.CreateLeaveRequestAsync(dto);
            return CreatedAtAction(nameof(GetLeaveRequestById), new { id = leaveRequest.Id }, leaveRequest);
        }

        [HttpPost("leave-requests/{id}/approve")]
        public async Task<IActionResult> ApproveLeaveRequest(int id, ApproveLeaveRequestDto dto)
        {
            await _hrService.ApproveLeaveRequestAsync(id, dto);
            return NoContent();
        }

        [HttpPost("leave-requests/{id}/reject")]
        public async Task<IActionResult> RejectLeaveRequest(int id, RejectLeaveRequestDto dto)
        {
            await _hrService.RejectLeaveRequestAsync(id, dto);
            return NoContent();
        }

        [HttpPost("leave-requests/{id}/acknowledge")]
        public async Task<IActionResult> AcknowledgeLeaveRequest(int id, EmployeeAcknowledgeDto dto)
        {
            await _hrService.AcknowledgeLeaveRequestAsync(id, dto);
            return NoContent();
        }

        #endregion

        #region Leave Balance Endpoints

        [HttpGet("leave-balances")]
        public async Task<ActionResult<IReadOnlyList<LeaveBalanceDto>>> GetAllLeaveBalances()
        {
            var leaveBalances = await _hrService.GetAllLeaveBalancesAsync();
            return Ok(leaveBalances);
        }

        [HttpGet("employees/{employeeId}/leave-balances")]
        public async Task<ActionResult<IReadOnlyList<LeaveBalanceDto>>> GetLeaveBalancesByEmployee(int employeeId)
        {
            var leaveBalances = await _hrService.GetLeaveBalancesByEmployeeAsync(employeeId);
            return Ok(leaveBalances);
        }

        #endregion

        #region Payroll Component Endpoints

        [HttpGet("payroll-components")]
        public async Task<ActionResult<IReadOnlyList<PayrollComponentDto>>> GetAllPayrollComponents()
        {
            var components = await _hrService.GetAllPayrollComponentsAsync();
            return Ok(components);
        }

        [HttpGet("payroll-components/{id}")]
        public async Task<ActionResult<PayrollComponentDto>> GetPayrollComponentById(int id)
        {
            var component = await _hrService.GetPayrollComponentByIdAsync(id);
            if (component == null)
                return NotFound();

            return Ok(component);
        }

        [HttpPost("payroll-components")]
        public async Task<ActionResult<PayrollComponentDto>> CreatePayrollComponent(CreatePayrollComponentDto dto)
        {
            var component = await _hrService.CreatePayrollComponentAsync(dto);
            return CreatedAtAction(nameof(GetPayrollComponentById), new { id = component.Id }, component);
        }

        [HttpPut("payroll-components/{id}")]
        public async Task<IActionResult> UpdatePayrollComponent(int id, UpdatePayrollComponentDto dto)
        {
            await _hrService.UpdatePayrollComponentAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("payroll-components/{id}")]
        public async Task<IActionResult> DeletePayrollComponent(int id)
        {
            await _hrService.DeletePayrollComponentAsync(id);
            return NoContent();
        }

        #endregion

        #region Reports

        [HttpGet("employees/{employeeId}/attendance-report")]
        public async Task<ActionResult<EmployeeAttendanceReportDto>> GetEmployeeAttendanceReport(
            int employeeId, [FromQuery] int year, [FromQuery] int month)
        {
            var report = await _hrService.GetEmployeeAttendanceReportAsync(employeeId, year, month);
            return Ok(report);
        }

        [HttpGet("payroll/calculate/{employeeId}/{payrollPeriodId}")]
        public async Task<ActionResult<PayrollCalculationResultDto>> CalculatePayroll(int employeeId, int payrollPeriodId)
        {
            var result = await _hrService.CalculatePayrollAsync(employeeId, payrollPeriodId);
            return Ok();
        }

        [HttpGet("payroll/calculate-period/{payrollPeriodId}")]
        public async Task<ActionResult<IReadOnlyList<PayrollCalculationResultDto>>> CalculatePayrollForPeriod(int payrollPeriodId)
        {
            var results = await _hrService.CalculatePayrollForPeriodAsync(payrollPeriodId);
            return Ok(results);
        }

        #endregion
    }
}