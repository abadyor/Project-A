using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum ComponentType
    {
        Earning,
        Deduction,
        Benefit,
        Tax
    }

    public enum ComponentCalculationType
    {
        Fixed,
        Percentage,
        Formula
    }

    public class PayrollComponent : BaseEntity
    {
        public string ComponentCode { get; set; } = string.Empty;
        public string ComponentName { get; set; } = string.Empty;
        public string ComponentNameAR { get; set; } = string.Empty;

        public ComponentType ComponentType { get; set; }
        public ComponentCalculationType CalculationType { get; set; }

        public bool IsTaxable { get; set; } = true;
        public bool IsMandatory { get; set; } = false;
        public bool IsActive { get; set; } = true;

        // Fixed amount or percentage
        public decimal? FixedAmount { get; set; }
        public decimal? Percentage { get; set; }
        public string? Formula { get; set; } // For complex calculations

        // Reference to base salary or other components
        public string? BaseComponentCode { get; set; }

        // Limits
        public decimal? MinimumAmount { get; set; }
        public decimal? MaximumAmount { get; set; }

        // Tax settings
        public decimal? TaxRate { get; set; }
        public bool IsSocialSecurityApplicable { get; set; } = true;

        // Navigation properties
        public ICollection<EmployeePayrollComponent> EmployeeComponents { get; set; } = new List<EmployeePayrollComponent>();
        public ICollection<PayrollEntry> PayrollEntries { get; set; } = new List<PayrollEntry>();
    }

    public class EmployeePayrollComponent : BaseEntity
    {
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public string ComponentCode { get; set; } = string.Empty;
        public PayrollComponent? Component { get; set; }

        public decimal Amount { get; set; }
        public decimal Percentage { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }

        public bool IsActive => EffectiveTo == null || EffectiveTo > DateTime.UtcNow;
    }

    public class PayrollEntry : BaseEntity
    {
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public int PayrollPeriodId { get; set; }
        public PayrollPeriod? PayrollPeriod { get; set; }

        public string ComponentCode { get; set; } = string.Empty;
        public PayrollComponent? Component { get; set; }

        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;

        public bool IsProcessed { get; set; } = false;
        public DateTime? ProcessedDate { get; set; }
    }

    public class PayrollPeriod : BaseEntity
    {
        public string PeriodCode { get; set; } = string.Empty; // e.g., "2024-01"
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime PaymentDate { get; set; }

        public bool IsClosed { get; set; } = false;
        public DateTime? ClosedDate { get; set; }

        // Totals
        public decimal TotalEarnings { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetPay { get; set; }

        // Navigation properties
        public ICollection<PayrollEntry> Entries { get; set; } = new List<PayrollEntry>();
    }
}




