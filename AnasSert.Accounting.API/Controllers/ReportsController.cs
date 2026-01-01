using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("available")]
        public async Task<ActionResult<IReadOnlyList<ReportDefinitionDto>>> GetAvailableReports()
        {
            return Ok(await _reportService.GetAvailableReportsAsync());
        }

        [HttpPost("execute")]
        public async Task<ActionResult<dynamic>> ExecuteReport(ExecuteReportRequest request)
        {
            // Return dynamic result. The frontend will know what to expect based on ReportCode.
            var result = await _reportService.ExecuteReportAsync(request);
            return Ok(result);
        }

        [HttpGet("history/{companyId}")]
        public async Task<ActionResult<IReadOnlyList<ReportHistoryDto>>> GetHistory(int companyId)
        {
            return Ok(await _reportService.GetReportHistoryAsync(companyId));
        }

        // ============================================
        // Advanced Reports Endpoints
        // ============================================

        [HttpGet("sales-monthly")]
        public async Task<ActionResult<IReadOnlyList<SalesMonthlyReportDto>>> GetSalesMonthlyReport(
            [FromQuery] int companyId, 
            [FromQuery] int year, 
            [FromQuery] int? month = null)
        {
            return Ok(await _reportService.GetSalesMonthlyReportAsync(companyId, year, month));
        }

        [HttpGet("operating-expenses")]
        public async Task<ActionResult<IReadOnlyList<OperatingExpensesReportDto>>> GetOperatingExpensesReport(
            [FromQuery] int companyId, 
            [FromQuery] DateTime startDate, 
            [FromQuery] DateTime endDate)
        {
            return Ok(await _reportService.GetOperatingExpensesReportAsync(companyId, startDate, endDate));
        }

        [HttpGet("kpi")]
        public async Task<ActionResult<KPIReportDto>> GetKPIReport(
            [FromQuery] int companyId, 
            [FromQuery] DateTime startDate, 
            [FromQuery] DateTime endDate)
        {
            return Ok(await _reportService.GetKPIReportAsync(companyId, startDate, endDate));
        }

        [HttpGet("revenue-by-project")]
        public async Task<ActionResult<IReadOnlyList<RevenueByProjectReportDto>>> GetRevenueByProjectReport(
            [FromQuery] int companyId, 
            [FromQuery] DateTime startDate, 
            [FromQuery] DateTime endDate)
        {
            return Ok(await _reportService.GetRevenueByProjectReportAsync(companyId, startDate, endDate));
        }

        [HttpGet("slow-moving-inventory")]
        public async Task<ActionResult<IReadOnlyList<SlowMovingInventoryReportDto>>> GetSlowMovingInventoryReport(
            [FromQuery] int companyId, 
            [FromQuery] int daysThreshold = 90)
        {
            return Ok(await _reportService.GetSlowMovingInventoryReportAsync(companyId, daysThreshold));
        }
    }
}
