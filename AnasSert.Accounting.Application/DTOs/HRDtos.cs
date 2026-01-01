using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    // Employee Attendance DTOs
    public class EmployeeAttendanceDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public decimal WorkingHours { get; set; }
        public string AttendanceType { get; set; } = "Regular";
        public string? Notes { get; set; }
        public DateTime AttendanceDate { get; set; }
        public bool IsPresent { get; set; }
        public TimeSpan? Duration { get; set; }
        public bool IsLate { get; set; }
        public bool IsEarlyDeparture { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreateEmployeeAttendanceDto
    {
        public int EmployeeId { get; set; }
        public DateTime? CheckInTime { get; set; }
        public string AttendanceType { get; set; } = "Regular";
        public string? Notes { get; set; }
    }

    public class UpdateEmployeeAttendanceDto
    {
        public DateTime? CheckOutTime { get; set; }
        public decimal? WorkingHours { get; set; }
        public string? AttendanceType { get; set; }
        public string? Notes { get; set; }
    }

    public class EmployeeAttendanceReportDto
    {
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int TotalDays { get; set; }
        public int PresentDays { get; set; }
        public int LateDays { get; set; }
        public int EarlyDepartureDays { get; set; }
        public decimal TotalWorkingHours { get; set; }
        public decimal AverageWorkingHours => PresentDays > 0 ? TotalWorkingHours / PresentDays : 0;
        public decimal AttendanceRate => TotalDays > 0 ? (decimal)PresentDays / TotalDays * 100 : 0;
    }

    // Leave Request DTOs
    public class LeaveRequestDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public LeaveType LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal DaysRequested { get; set; }
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        public string? Reason { get; set; }
        public string? ApproverComments { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public int? ApproverId { get; set; }
        public string? ApproverName { get; set; }
        public int LeaveDuration { get; set; }
        public bool IsApproved { get; set; }
        public bool IsPending { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreateLeaveRequestDto
    {
        public int EmployeeId { get; set; }
        public LeaveType LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal DaysRequested { get; set; }
        public string? Reason { get; set; }
    }

    public class UpdateLeaveRequestDto
    {
        public LeaveType? LeaveType { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? DaysRequested { get; set; }
        public string? Reason { get; set; }
        public LeaveStatus? Status { get; set; }
        public string? ApproverComments { get; set; }
    }

    public class ApproveLeaveRequestDto
    {
        public string Comments { get; set; } = string.Empty;
    }

    public class RejectLeaveRequestDto
    {
        public string Comments { get; set; } = string.Empty;
    }

    public class EmployeeAcknowledgeDto
    {
        public string EmployeeComments { get; set; } = string.Empty;
    }

    public class LeaveBalanceDto
    {
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public int Year { get; set; }
        public LeaveType LeaveType { get; set; }
        public decimal EntitledDays { get; set; }
        public decimal UsedDays { get; set; }
        public decimal RemainingDays { get; set; }
        public decimal UtilizationRate { get; set; }
        public bool IsExhausted { get; set; }
    }

    // Payroll DTOs
    public class PayrollComponentDto
    {
        public int Id { get; set; }
        public string ComponentCode { get; set; } = string.Empty;
        public string ComponentName { get; set; } = string.Empty;
        public string ComponentNameAR { get; set; } = string.Empty;
        public ComponentType ComponentType { get; set; }
        public ComponentCalculationType CalculationType { get; set; }
        public bool IsTaxable { get; set; } = true;
        public bool IsMandatory { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public decimal? FixedAmount { get; set; }
        public decimal? Percentage { get; set; }
        public string? Formula { get; set; }
        public string? BaseComponentCode { get; set; }
        public decimal? MinimumAmount { get; set; }
        public decimal? MaximumAmount { get; set; }
        public decimal? TaxRate { get; set; }
        public bool IsSocialSecurityApplicable { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreatePayrollComponentDto
    {
        public string ComponentCode { get; set; } = string.Empty;
        public string ComponentName { get; set; } = string.Empty;
        public string ComponentNameAR { get; set; } = string.Empty;
        public ComponentType ComponentType { get; set; }
        public ComponentCalculationType CalculationType { get; set; }
        public bool IsTaxable { get; set; } = true;
        public bool IsMandatory { get; set; } = false;
        public decimal? FixedAmount { get; set; }
        public decimal? Percentage { get; set; }
        public string? Formula { get; set; }
        public string? BaseComponentCode { get; set; }
        public decimal? MinimumAmount { get; set; }
        public decimal? MaximumAmount { get; set; }
        public decimal? TaxRate { get; set; }
        public bool IsSocialSecurityApplicable { get; set; } = true;
    }

    public class UpdatePayrollComponentDto
    {
        public string? ComponentName { get; set; }
        public string? ComponentNameAR { get; set; }
        public ComponentType? ComponentType { get; set; }
        public ComponentCalculationType? CalculationType { get; set; }
        public bool? IsTaxable { get; set; }
        public bool? IsMandatory { get; set; }
        public bool? IsActive { get; set; }
        public decimal? FixedAmount { get; set; }
        public decimal? Percentage { get; set; }
        public string? Formula { get; set; }
        public string? BaseComponentCode { get; set; }
        public decimal? MinimumAmount { get; set; }
        public decimal? MaximumAmount { get; set; }
        public decimal? TaxRate { get; set; }
        public bool? IsSocialSecurityApplicable { get; set; }
    }

    public class PayrollEntryDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public int PayrollPeriodId { get; set; }
        public string? PeriodName { get; set; }
        public int PayrollComponentId { get; set; }
        public string ComponentCode { get; set; } = string.Empty;
        public PayrollComponentDto? Component { get; set; }
        public string? ComponentName { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsProcessed { get; set; } = false;
        public DateTime? ProcessedDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreatePayrollEntryDto
    {
        public int EmployeeId { get; set; }
        public int PayrollPeriodId { get; set; }
        public string ComponentCode { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class UpdatePayrollEntryDto
    {
        public decimal? Amount { get; set; }
        public string? Description { get; set; }
        public bool? IsProcessed { get; set; }
    }

    public class PayrollPeriodDto
    {
        public int Id { get; set; }
        public string PeriodCode { get; set; } = string.Empty;
        public string PeriodName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime PaymentDate { get; set; }
        public bool IsClosed { get; set; } = false;
        public DateTime? ClosedDate { get; set; }
        public decimal TotalEarnings { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetPay { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreatePayrollPeriodDto
    {
        public string PeriodCode { get; set; } = string.Empty;
        public string PeriodName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime PaymentDate { get; set; }
    }

    public class UpdatePayrollPeriodDto
    {
        public bool? IsClosed { get; set; }
        public decimal? TotalEarnings { get; set; }
        public decimal? TotalDeductions { get; set; }
        public decimal? NetPay { get; set; }
    }

    public class PayrollCalculationResultDto
    {
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public int PayrollPeriodId { get; set; }
        public string? PeriodName { get; set; }
        public decimal TotalEarnings { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetPay { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal SocialSecurityAmount { get; set; }
    }

    // Employee Payroll Component DTOs
    public class EmployeePayrollComponentDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public int PayrollComponentId { get; set; }
        public string? ComponentName { get; set; }
        public decimal Value { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateEmployeePayrollComponentDto
    {
        public int EmployeeId { get; set; }
        public int PayrollComponentId { get; set; }
        public decimal Value { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateEmployeePayrollComponentDto
    {
        public decimal? Value { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? IsActive { get; set; }
    }
}
