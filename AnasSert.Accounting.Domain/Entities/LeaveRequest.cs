using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum LeaveType
    {
        Annual,
        Sick,
        Maternity,
        Paternity,
        Emergency,
        Unpaid,
        Study,
        Hajj
    }

    public enum LeaveStatus
    {
        Pending,
        Approved,
        Rejected,
        Cancelled,
        PartiallyApproved
    }

    public class LeaveRequest : BaseEntity
    {
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public LeaveType LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal DaysRequested { get; set; }
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;

        public string? Reason { get; set; }
        public string? ApproverComments { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public string? EmployeeComments { get; set; }
        public DateTime? EmployeeAckDate { get; set; }

        public int? ApproverId { get; set; }
        public Employee? Approver { get; set; }

        // Calculated properties
        public int LeaveDuration => (EndDate - StartDate).Days + 1;
        public bool IsApproved => Status == LeaveStatus.Approved || Status == LeaveStatus.PartiallyApproved;
        public bool IsPending => Status == LeaveStatus.Pending;

        // Navigation properties
        public ICollection<LeaveBalance> LeaveBalances { get; set; } = new List<LeaveBalance>();
    }

    public class LeaveBalance : BaseEntity
    {
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public int Year { get; set; }
        public LeaveType LeaveType { get; set; }

        public decimal EntitledDays { get; set; }
        public decimal UsedDays { get; set; }
        public decimal RemainingDays { get; set; }

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        // Calculated properties
        public decimal UtilizationRate => EntitledDays > 0 ? (UsedDays / EntitledDays) * 100 : 0;
        public bool IsExhausted => RemainingDays <= 0;
    }
}
