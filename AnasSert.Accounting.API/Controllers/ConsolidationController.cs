using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ConsolidationController : ControllerBase
    {
        private readonly IConsolidationService _consolidationService;

        public ConsolidationController(IConsolidationService consolidationService)
        {
            _consolidationService = consolidationService;
        }

        [HttpPost("runs")]
        public async Task<ActionResult<ConsolidationRunDto>> CreateConsolidationRun(CreateConsolidationRunDto request)
        {
            return Ok(await _consolidationService.CreateConsolidationRunAsync(request));
        }

        [HttpPost("runs/{id}/execute")]
        public async Task<ActionResult<ConsolidationRunDto>> ExecuteConsolidation(int id)
        {
            try
            {
                return Ok(await _consolidationService.ExecuteConsolidationAsync(id));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("runs")]
        public async Task<ActionResult<IReadOnlyList<ConsolidationRunDto>>> GetAllConsolidationRuns()
        {
            return Ok(await _consolidationService.GetAllConsolidationRunsAsync());
        }

        [HttpGet("runs/{id}")]
        public async Task<ActionResult<ConsolidationRunDto>> GetConsolidationRunById(int id)
        {
            var run = await _consolidationService.GetConsolidationRunByIdAsync(id);
            if (run == null)
                return NotFound();
            
            return Ok(run);
        }

        [HttpGet("runs/{id}/balance-sheet")]
        public async Task<ActionResult<ConsolidatedBalanceSheetDto>> GetConsolidatedBalanceSheet(int id)
        {
            try
            {
                return Ok(await _consolidationService.GetConsolidatedBalanceSheetAsync(id));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("runs/{id}/income-statement")]
        public async Task<ActionResult<ConsolidatedIncomeStatementDto>> GetConsolidatedIncomeStatement(int id)
        {
            try
            {
                return Ok(await _consolidationService.GetConsolidatedIncomeStatementAsync(id));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("currency-rates")]
        public async Task<ActionResult<CurrencyRateDto>> CreateCurrencyRate(CreateCurrencyRateDto request)
        {
            return Ok(await _consolidationService.CreateCurrencyRateAsync(request));
        }

        [HttpGet("exchange-rate")]
        public async Task<ActionResult<decimal>> GetExchangeRate(
            [FromQuery] string fromCurrency,
            [FromQuery] string toCurrency,
            [FromQuery] DateTime date)
        {
            return Ok(await _consolidationService.GetExchangeRateAsync(fromCurrency, toCurrency, date));
        }
    }
}









