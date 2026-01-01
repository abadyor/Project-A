using System;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum PayrollPaymentStatus
    {
        Pending,
        Paid,
        OnHold,
        Deducted
    }

    public enum EmployeeStatus
    {
        Active = 0,
        Inactive = 1,
        Terminated = 2,
        OnLeave = 3,
        Suspended = 4
    }

    public class Payroll : BaseEntity
    {
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public int PayrollPeriodId { get; set; }
        public PayrollPeriod? PayrollPeriod { get; set; }
        
        public DateTime PayrollDate { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; } = 0;
        public decimal Deductions { get; set; } = 0;
        public decimal NetSalary { get; set; }
        
        public string? PaymentMethod { get; set; }
        public PayrollPaymentStatus PaymentStatus { get; set; }
        
        public int? JournalId { get; set; }
        public GeneralJournal? Journal { get; set; }
    }
}
