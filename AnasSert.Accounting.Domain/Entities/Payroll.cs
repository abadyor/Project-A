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

    public class Employee : BaseEntity
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeNameAR { get; set; } = string.Empty;
        public string? EmployeeNameEN { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public string? Position { get; set; }
        public string? Department { get; set; }
        public decimal BasicSalary { get; set; }
        public string? BankAccountNumber { get; set; }
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        
        public int? CostCenterId { get; set; }
        public CostCenter? CostCenter { get; set; }
        
        public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;
        public bool IsActive => Status == EmployeeStatus.Active;
        public ICollection<Payroll> Payrolls { get; set; } = new List<Payroll>();
    }

    public class Payroll : BaseEntity
    {
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        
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
