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
    public class PayrollController : BaseController<PayrollEntry, PayrollEntryDto, CreatePayrollEntryDto, UpdatePayrollEntryDto>
    {
        private readonly IGenericService<PayrollEntry, PayrollEntryDto, CreatePayrollEntryDto, UpdatePayrollEntryDto> _payrollService;
        private readonly IGenericService<PayrollComponent, PayrollComponentDto, CreatePayrollComponentDto, UpdatePayrollComponentDto> _componentService;
        private readonly IGenericService<PayrollPeriod, PayrollPeriodDto, CreatePayrollPeriodDto, UpdatePayrollPeriodDto> _periodService;

        public PayrollController(
            IGenericService<PayrollEntry, PayrollEntryDto, CreatePayrollEntryDto, UpdatePayrollEntryDto> payrollService,
            IGenericService<PayrollComponent, PayrollComponentDto, CreatePayrollComponentDto, UpdatePayrollComponentDto> componentService,
            IGenericService<PayrollPeriod, PayrollPeriodDto, CreatePayrollPeriodDto, UpdatePayrollPeriodDto> periodService)
            : base(payrollService)
        {
            _payrollService = payrollService;
            _componentService = componentService;
            _periodService = periodService;
        }

        [HttpGet("components")]
        public async Task<ActionResult<IReadOnlyList<PayrollComponentDto>>> GetPayrollComponents()
        {
            try
            {
                var components = await _componentService.GetAllAsync();
                return Ok(components);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("components")]
        public async Task<ActionResult<PayrollComponentDto>> CreatePayrollComponent(CreatePayrollComponentDto dto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
                var result = await _componentService.CreateAsync(dto, userId);
                return CreatedAtAction(nameof(GetPayrollComponents), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("periods")]
        public async Task<ActionResult<IReadOnlyList<PayrollPeriodDto>>> GetPayrollPeriods()
        {
            try
            {
                var periods = await _periodService.GetAllAsync();
                return Ok(periods);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("periods")]
        public async Task<ActionResult<PayrollPeriodDto>> CreatePayrollPeriod(CreatePayrollPeriodDto dto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
                var result = await _periodService.CreateAsync(dto, userId);
                return CreatedAtAction(nameof(GetPayrollPeriods), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("employee/{employeeId}/period/{periodId}")]
        public async Task<ActionResult<IReadOnlyList<PayrollEntryDto>>> GetEmployeePayroll(int employeeId, int periodId)
        {
            try
            {
                var entries = await _payrollService.GetAllAsync();
                var employeePayroll = entries.Where(e =>
                    e.EmployeeId == employeeId && e.PayrollPeriodId == periodId).ToList();
                return Ok(employeePayroll);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("calculate/{employeeId}/{periodId}")]
        public async Task<ActionResult<PayrollCalculationResultDto>> CalculatePayroll(int employeeId, int periodId)
        {
            try
            {
                // This would typically be handled by a payroll calculation service
                // For now, returning a basic calculation
                var entries = await _payrollService.GetAllAsync();
                var periodEntries = entries.Where(e =>
                    e.EmployeeId == employeeId && e.PayrollPeriodId == periodId).ToList();

                var result = new PayrollCalculationResultDto
                {
                    EmployeeId = employeeId,
                    PayrollPeriodId = periodId,
                    TotalEarnings = periodEntries.Where(e => e.Component?.ComponentType == ComponentType.Earning).Sum(e => e.Amount),
                    TotalDeductions = periodEntries.Where(e => e.Component?.ComponentType == ComponentType.Deduction).Sum(e => e.Amount),
                    NetPay = periodEntries.Where(e => e.Component?.ComponentType == ComponentType.Earning).Sum(e => e.Amount) -
                            periodEntries.Where(e => e.Component?.ComponentType == ComponentType.Deduction).Sum(e => e.Amount)
                };

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("period/{periodId}/close")]
        public async Task<ActionResult<PayrollPeriodDto>> ClosePayrollPeriod(int periodId)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";

                // Get current period
                var period = await _periodService.GetByIdAsync(periodId);
                if (period == null)
                    return NotFound("Payroll period not found");

                // Calculate totals
                var entries = await _payrollService.GetAllAsync();
                var periodEntries = entries.Where(e => e.PayrollPeriodId == periodId).ToList();

                var updateDto = new UpdatePayrollPeriodDto
                {
                    IsClosed = true,
                    TotalEarnings = periodEntries.Where(e => e.Component?.ComponentType == ComponentType.Earning).Sum(e => e.Amount),
                    TotalDeductions = periodEntries.Where(e => e.Component?.ComponentType == ComponentType.Deduction).Sum(e => e.Amount),
                    NetPay = periodEntries.Where(e => e.Component?.ComponentType == ComponentType.Earning).Sum(e => e.Amount) -
                            periodEntries.Where(e => e.Component?.ComponentType == ComponentType.Deduction).Sum(e => e.Amount)
                };

                await _periodService.UpdateAsync(periodId, updateDto, userId);
                return Ok();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
