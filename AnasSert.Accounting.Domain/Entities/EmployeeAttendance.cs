using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public class EmployeeAttendance : BaseEntity
    {
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        public DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public decimal WorkingHours { get; set; }
        public string AttendanceType { get; set; } = "Regular"; // Regular, Overtime, Leave

        public string? Notes { get; set; }
        public DateTime AttendanceDate => CheckInTime.Date;

        // Calculated properties
        public bool IsPresent => CheckOutTime.HasValue;
        public TimeSpan? Duration => CheckOutTime.HasValue ? CheckOutTime.Value - CheckInTime : null;
        public bool IsLate => CheckInTime.TimeOfDay > new TimeSpan(9, 0, 0); // Assuming 9 AM start time
        public bool IsEarlyDeparture => CheckOutTime.HasValue && CheckOutTime.Value.TimeOfDay < new TimeSpan(17, 0, 0); // Assuming 5 PM end time
    }
}




