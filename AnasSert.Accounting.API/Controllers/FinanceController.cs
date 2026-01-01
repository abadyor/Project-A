using System.Collections.Generic;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FinanceController : ControllerBase
    {
        private readonly IFinanceService _financeService;

        public FinanceController(IFinanceService financeService)
        {
            _financeService = financeService;
        }

        [HttpGet("periods")]
        public async Task<ActionResult<IReadOnlyList<FinancialPeriodDto>>> GetAllPeriods()
        {
            return Ok(await _financeService.GetAllPeriodsAsync());
        }

        [HttpGet("periods/{id}")]
        public async Task<ActionResult<FinancialPeriodDto>> GetPeriodById(int id)
        {
            return Ok(await _financeService.GetPeriodByIdAsync(id));
        }

        [HttpPost("periods")]
        public async Task<ActionResult<FinancialPeriodDto>> CreatePeriod(CreateFinancialPeriodDto periodDto)
        {
            return Ok(await _financeService.CreatePeriodAsync(periodDto));
        }

        [HttpPut("periods/{id}")]
        public async Task<ActionResult> UpdatePeriod(int id, UpdateFinancialPeriodDto periodDto)
        {
            await _financeService.UpdatePeriodAsync(id, periodDto);
            return NoContent();
        }

        [HttpDelete("periods/{id}")]
        public async Task<ActionResult> DeletePeriod(int id)
        {
            await _financeService.DeletePeriodAsync(id);
            return NoContent();
        }

        // Closing Entries
        [HttpGet("closing-entries")]
        public async Task<ActionResult<IReadOnlyList<ClosingEntryDto>>> GetAllClosingEntries()
        {
            return Ok(await _financeService.GetAllClosingEntriesAsync());
        }

        [HttpGet("closing-entries/{id}")]
        public async Task<ActionResult<ClosingEntryDto>> GetClosingEntryById(int id)
        {
            return Ok(await _financeService.GetClosingEntryByIdAsync(id));
        }

        [HttpPost("periods/close")]
        public async Task<ActionResult<ClosingEntryDto>> ClosePeriod(ClosingEntryDto closingDto)
        {
            return Ok(await _financeService.ClosePeriodAsync(closingDto));
        }

        [HttpPut("closing-entries/{id}")]
        public async Task<ActionResult> UpdateClosingEntry(int id, UpdateClosingEntryDto closingDto)
        {
            await _financeService.UpdateClosingEntryAsync(id, closingDto);
            return NoContent();
        }

        [HttpDelete("closing-entries/{id}")]
        public async Task<ActionResult> DeleteClosingEntry(int id)
        {
            await _financeService.DeleteClosingEntryAsync(id);
            return NoContent();
        }

        // Settlements
        [HttpGet("settlements")]
        public async Task<ActionResult<IReadOnlyList<IntercompanySettlementDto>>> GetAllSettlements()
        {
            return Ok(await _financeService.GetAllSettlementsAsync());
        }

        [HttpGet("settlements/{id}")]
        public async Task<ActionResult<IntercompanySettlementDto>> GetSettlementById(int id)
        {
            return Ok(await _financeService.GetSettlementByIdAsync(id));
        }

        [HttpPost("settlements")]
        public async Task<ActionResult<IntercompanySettlementDto>> CreateSettlement(IntercompanySettlementDto settlementDto)
        {
            return Ok(await _financeService.CreateSettlementAsync(settlementDto));
        }

        [HttpPut("settlements/{id}")]
        public async Task<ActionResult> UpdateSettlement(int id, UpdateIntercompanySettlementDto settlementDto)
        {
            await _financeService.UpdateSettlementAsync(id, settlementDto);
            return NoContent();
        }

        [HttpDelete("settlements/{id}")]
        public async Task<ActionResult> DeleteSettlement(int id)
        {
            await _financeService.DeleteSettlementAsync(id);
            return NoContent();
        }
    }
}
