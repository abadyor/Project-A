using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeNameAR { get; set; } = string.Empty;
        public string? EmployeeNameEN { get; set; }
        public string NationalId { get; set; } = string.Empty;
        public string? Position { get; set; }
        public string? Department { get; set; }
        public decimal BasicSalary { get; set; }
        public string? BankAccountNumber { get; set; }
        public int CompanyId { get; set; }
        public int? CostCenterId { get; set; }
        public EmployeeStatus Status { get; set; }
        public bool IsActive { get; set; }
        public IReadOnlyList<PayrollDto> PayrollHistory { get; set; } = new List<PayrollDto>();
    }

    public class CreateEmployeeDto
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeNameAR { get; set; } = string.Empty;
        public string? EmployeeNameEN { get; set; }
        public string NationalId { get; set; } = string.Empty;
        public string? Position { get; set; }
        public string? Department { get; set; }
        public decimal BasicSalary { get; set; }
        public string? BankAccountNumber { get; set; }
        public int CompanyId { get; set; }
        public int? CostCenterId { get; set; }
    }

    public class UpdateEmployeeDto
    {
        public string EmployeeNameAR { get; set; } = string.Empty;
        public string? EmployeeNameEN { get; set; }
        public string? Position { get; set; }
        public string? Department { get; set; }
        public decimal BasicSalary { get; set; }
        public string? BankAccountNumber { get; set; }
        public int? CostCenterId { get; set; }
    }
}
