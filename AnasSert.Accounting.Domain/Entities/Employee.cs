using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public class Employee : BaseEntity
    {
        public string EmployeeCode { get; set; } = string.Empty;

        [NotMapped]
        public string EmployeeName 
        { 
            get => string.IsNullOrEmpty(EmployeeNameEN) ? EmployeeNameAR : EmployeeNameEN;
            set { /* Compatibility setter */ }
        }

        [NotMapped]
        public string NameAR 
        { 
            get => EmployeeNameAR; 
            set => EmployeeNameAR = value; 
        }

        public string EmployeeNameAR { get; set; } = string.Empty;
        public string? EmployeeNameEN { get; set; }

        [NotMapped]
        public string FirstName 
        { 
            get => GetNamePart(0);
            set { /* Compatibility setter */ }
        }

        [NotMapped]
        public string LastName 
        { 
            get => GetNamePart(1);
            set { /* Compatibility setter */ }
        }

        public string NationalId { get; set; } = string.Empty;
        public string? Position { get; set; }
        public string? Department { get; set; }
        public decimal BasicSalary { get; set; }
        public string? BankAccountNumber { get; set; }
        public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;

        [NotMapped]
        public bool IsActive 
        { 
            get => Status == EmployeeStatus.Active;
            set { if (value) Status = EmployeeStatus.Active; else if (Status == EmployeeStatus.Active) Status = EmployeeStatus.Suspended; }
        }
        
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        
        public int? CostCenterId { get; set; }
        public CostCenter? CostCenter { get; set; }
        
        public ICollection<Payroll> Payrolls { get; set; } = new List<Payroll>();
        public ICollection<EmployeeAttendance> Attendances { get; set; } = new List<EmployeeAttendance>();

        private string GetNamePart(int index)
        {
            var fullName = EmployeeName;
            if (string.IsNullOrEmpty(fullName)) return string.Empty;
            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (index == 0) return parts.Length > 0 ? parts[0] : string.Empty;
            return parts.Length > 1 ? string.Join(" ", parts[1..]) : string.Empty;
        }
    }
}
