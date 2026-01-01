using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;

namespace AnasSert.Accounting.Application.Interfaces
{
    public interface IReportService
    {
        Task<IReadOnlyList<ReportDefinitionDto>> GetAvailableReportsAsync();
        Task<ReportDefinitionDto?> GetReportDefinitionAsync(string reportCode);
        Task<dynamic> ExecuteReportAsync(ExecuteReportRequest request);
        Task<IReadOnlyList<ReportHistoryDto>> GetReportHistoryAsync(int companyId);
        
        // Advanced Reports
        Task<IReadOnlyList<SalesMonthlyReportDto>> GetSalesMonthlyReportAsync(int companyId, int year, int? month = null);
        Task<IReadOnlyList<OperatingExpensesReportDto>> GetOperatingExpensesReportAsync(int companyId, DateTime startDate, DateTime endDate);
        Task<KPIReportDto> GetKPIReportAsync(int companyId, DateTime startDate, DateTime endDate);
        Task<IReadOnlyList<RevenueByProjectReportDto>> GetRevenueByProjectReportAsync(int companyId, DateTime startDate, DateTime endDate);
        Task<IReadOnlyList<SlowMovingInventoryReportDto>> GetSlowMovingInventoryReportAsync(int companyId, int daysThreshold = 90);
    }
}
