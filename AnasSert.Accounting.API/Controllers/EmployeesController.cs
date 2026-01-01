using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/HR/[controller]")]
    public class EmployeesController : BaseController<Employee, EmployeeDto, CreateEmployeeDto, UpdateEmployeeDto>
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService service) : base(service)
        {
            _employeeService = service;
        }

        [HttpPost]
        public override async Task<ActionResult<EmployeeDto>> Create([FromBody] CreateEmployeeDto createDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            var result = await _employeeService.CreateAsync(createDto, userId);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public override async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeDto updateDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _employeeService.UpdateAsync(id, updateDto, userId);
            return NoContent();
        }

        // عمليات إدارة الموظفين
        [HttpPost("{id}/process-payroll")]
        public async Task<IActionResult> ProcessPayroll(int id, [FromBody] PayrollDto payrollDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _employeeService.ProcessPayrollAsync(id, payrollDto, userId);
            return NoContent();
        }

        [HttpPost("{id}/terminate")]
        public async Task<IActionResult> Terminate(int id, [FromBody] TerminationDto terminationDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _employeeService.TerminateAsync(id, userId, terminationDto.Reason);
            return NoContent();
        }

        [HttpPost("{id}/suspend")]
        public async Task<IActionResult> Suspend(int id, [FromBody] SuspensionDto suspensionDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _employeeService.SuspendAsync(id, userId, suspensionDto.Reason);
            return NoContent();
        }

        [HttpPost("{id}/reactivate")]
        public async Task<IActionResult> Reactivate(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _employeeService.ReactivateAsync(id, userId);
            return NoContent();
        }

        [HttpPost("{id}/put-on-leave")]
        public async Task<IActionResult> PutOnLeave(int id, [FromBody] LeaveDto leaveDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _employeeService.PutOnLeaveAsync(id, userId, leaveDto.StartDate, leaveDto.EndDate);
            return NoContent();
        }

        // عرض البيانات
        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetDetails(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        [HttpGet("{id}/payroll-history")]
        public async Task<IActionResult> GetPayrollHistory(int id)
        {
            var history = await _employeeService.GetPayrollHistoryAsync(id);
            return Ok(history);
        }

        // إنشاء قيد الراتب
        [HttpPost("payrolls/{payrollId}/generate-journal")]
        public async Task<IActionResult> GeneratePayrollJournal(int payrollId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            var journal = await _employeeService.GeneratePayrollJournalAsync(payrollId, userId);
            return CreatedAtAction("GetById", "GeneralJournals", new { id = journal.Id }, journal);
        }
    }

    // DTOs إضافية
    public class TerminationDto
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class SuspensionDto
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class LeaveDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
