using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/HR/payrolls")]
    [Authorize]
    public class PayrollController : BaseController<Payroll, PayrollDto, CreatePayrollDto, UpdatePayrollDto>
    {
        private readonly IGenericService<Payroll, PayrollDto, CreatePayrollDto, UpdatePayrollDto> _payrollService;
        private readonly IGenericService<PayrollComponent, PayrollComponentDto, CreatePayrollComponentDto, UpdatePayrollComponentDto> _componentService;
        private readonly IGenericService<PayrollPeriod, PayrollPeriodDto, CreatePayrollPeriodDto, UpdatePayrollPeriodDto> _periodService;
        private readonly IHRService _hrService;

        public PayrollController(
            IGenericService<Payroll, PayrollDto, CreatePayrollDto, UpdatePayrollDto> payrollService,
            IGenericService<PayrollComponent, PayrollComponentDto, CreatePayrollComponentDto, UpdatePayrollComponentDto> componentService,
            IGenericService<PayrollPeriod, PayrollPeriodDto, CreatePayrollPeriodDto, UpdatePayrollPeriodDto> periodService,
            IHRService hrService)
            : base(payrollService)
        {
            _payrollService = payrollService;
            _componentService = componentService;
            _periodService = periodService;
            _hrService = hrService;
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
                var entries = await _hrService.GetPayrollEntriesByPeriodAsync(periodId);
                var employeePayroll = entries.Where(e => e.EmployeeId == employeeId).ToList();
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
                var result = await _hrService.CalculatePayrollAsync(employeeId, periodId);
                return Ok(result);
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
                var period = await _hrService.GetPayrollPeriodByIdAsync(periodId);
                if (period == null)
                    return NotFound("Payroll period not found");

                // Get entries to calculate totals
                var entries = await _hrService.GetPayrollEntriesByPeriodAsync(periodId);

                var updateDto = new UpdatePayrollPeriodDto
                {
                    IsClosed = true,
                    TotalEarnings = entries.Where(e => e.Component?.ComponentType == ComponentType.Earning).Sum(e => e.Amount),
                    TotalDeductions = entries.Where(e => e.Component?.ComponentType == ComponentType.Deduction).Sum(e => e.Amount),
                    NetPay = entries.Where(e => e.Component?.ComponentType == ComponentType.Earning).Sum(e => e.Amount) -
                            entries.Where(e => e.Component?.ComponentType == ComponentType.Deduction).Sum(e => e.Amount)
                };

                await _hrService.UpdatePayrollPeriodAsync(periodId, updateDto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
