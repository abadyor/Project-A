using System;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{

    public class PayrollDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public int PayrollPeriodId { get; set; }
        public DateTime PayrollDate { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalary { get; set; }
        public string? PaymentMethod { get; set; }
        public PayrollPaymentStatus PaymentStatus { get; set; }
        public int? JournalId { get; set; }
    }

    public class CreatePayrollDto
    {
        public int EmployeeId { get; set; }
        public int PayrollPeriodId { get; set; }
        public DateTime PayrollDate { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalary { get; set; }
        public string? PaymentMethod { get; set; }
        public PayrollPaymentStatus PaymentStatus { get; set; }
        public int? JournalId { get; set; }
    }

    public class UpdatePayrollDto : CreatePayrollDto
    {
    }
}
