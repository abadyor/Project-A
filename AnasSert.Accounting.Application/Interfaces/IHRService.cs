using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Interfaces
{
    public interface IHRService
    {
        // Employee Attendance methods
        Task<IReadOnlyList<EmployeeAttendanceDto>> GetAllAttendancesAsync();
        Task<EmployeeAttendanceDto?> GetAttendanceByIdAsync(int id);
        Task<IReadOnlyList<EmployeeAttendanceDto>> GetAttendancesByEmployeeAsync(int employeeId);
        Task<IReadOnlyList<EmployeeAttendanceDto>> GetAttendancesByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IReadOnlyList<EmployeeAttendanceDto>> GetAttendanceReportAsync(int? employeeId, DateTime? startDate, DateTime? endDate);
        Task<EmployeeAttendanceDto> CreateAttendanceAsync(CreateEmployeeAttendanceDto dto);
        Task UpdateAttendanceAsync(int id, UpdateEmployeeAttendanceDto dto);
        Task DeleteAttendanceAsync(int id);

        // Leave Request methods
        Task<IReadOnlyList<LeaveRequestDto>> GetAllLeaveRequestsAsync();
        Task<LeaveRequestDto?> GetLeaveRequestByIdAsync(int id);
        Task<IReadOnlyList<LeaveRequestDto>> GetLeaveRequestsByEmployeeAsync(int employeeId);
        Task<IReadOnlyList<LeaveRequestDto>> GetPendingLeaveRequestsAsync();
        Task<LeaveRequestDto> CreateLeaveRequestAsync(CreateLeaveRequestDto dto);
        Task ApproveLeaveRequestAsync(int id, ApproveLeaveRequestDto dto);
        Task RejectLeaveRequestAsync(int id, RejectLeaveRequestDto dto);
        Task UpdateLeaveRequestAsync(int id, UpdateLeaveRequestDto dto);
        Task DeleteLeaveRequestAsync(int id);
        Task<EmployeeAcknowledgeDto> AcknowledgeLeaveRequestAsync(int id, EmployeeAcknowledgeDto dto);

        // Leave Balance methods
        Task<IReadOnlyList<LeaveBalanceDto>> GetAllLeaveBalancesAsync();
        Task<IReadOnlyList<LeaveBalanceDto>> GetLeaveBalancesByEmployeeAsync(int employeeId);
        Task UpdateLeaveBalanceAsync(int employeeId, int year, LeaveType leaveType, decimal usedDays);

        // Payroll methods
        Task<IReadOnlyList<PayrollComponentDto>> GetAllPayrollComponentsAsync();
        Task<PayrollComponentDto?> GetPayrollComponentByIdAsync(int id);
        Task<PayrollComponentDto> CreatePayrollComponentAsync(CreatePayrollComponentDto dto);
        Task UpdatePayrollComponentAsync(int id, UpdatePayrollComponentDto dto);
        Task DeletePayrollComponentAsync(int id);
        Task<IReadOnlyList<PayrollComponentDto>> GetActivePayrollComponentsAsync();
        Task<IReadOnlyList<PayrollComponentDto>> GetPayrollComponentsByTypeAsync(string componentType);

        // Payroll Entry methods
        Task<IReadOnlyList<PayrollEntryDto>> GetAllPayrollEntriesAsync();
        Task<IReadOnlyList<PayrollEntryDto>> GetPayrollEntriesByPeriodAsync(int payrollPeriodId);
        Task<PayrollEntryDto> CreatePayrollEntryAsync(CreatePayrollEntryDto dto);
        Task UpdatePayrollEntryAsync(int id, UpdatePayrollEntryDto dto);
        Task DeletePayrollEntryAsync(int id);

        // Payroll Period methods
        Task<IReadOnlyList<PayrollPeriodDto>> GetAllPayrollPeriodsAsync();
        Task<PayrollPeriodDto?> GetPayrollPeriodByIdAsync(int id);
        Task<PayrollPeriodDto> CreatePayrollPeriodAsync(CreatePayrollPeriodDto dto);
        Task UpdatePayrollPeriodAsync(int id, UpdatePayrollPeriodDto dto);
        Task DeletePayrollPeriodAsync(int id);

        // Calculations and reports
        Task<EmployeeAttendanceReportDto> GetEmployeeAttendanceReportAsync(int employeeId, int year, int month);
        Task<PayrollCalculationResultDto> CalculatePayrollAsync(int employeeId, int payrollPeriodId);
        Task<IReadOnlyList<PayrollCalculationResultDto>> CalculatePayrollForPeriodAsync(int payrollPeriodId);
    }
}
