using System;
using System.Linq.Expressions;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Specifications
{
    public class AttendanceByEmployeeSpecification : BaseSpecification<EmployeeAttendance>
    {
        public AttendanceByEmployeeSpecification(int employeeId)
        {
            Criteria = a => a.EmployeeId == employeeId;
            AddInclude(a => a.Employee);
            ApplyOrderByDescending(a => a.CheckInTime);
        }
    }

    public class AttendanceByDateRangeSpecification : BaseSpecification<EmployeeAttendance>
    {
        public AttendanceByDateRangeSpecification(DateTime startDate, DateTime endDate)
        {
            Criteria = a => a.AttendanceDate >= startDate.Date && a.AttendanceDate <= endDate.Date;
            AddInclude(a => a.Employee);
            ApplyOrderByDescending(a => a.CheckInTime);
        }
    }

    public class PendingLeaveRequestsSpecification : BaseSpecification<LeaveRequest>
    {
        public PendingLeaveRequestsSpecification()
        {
            Criteria = lr => lr.Status == LeaveStatus.Pending;
            AddInclude(lr => lr.Employee);
            AddInclude(lr => lr.Approver);
            ApplyOrderBy(lr => lr.StartDate);
        }
    }

    public class LeaveRequestsByEmployeeSpecification : BaseSpecification<LeaveRequest>
    {
        public LeaveRequestsByEmployeeSpecification(int employeeId)
        {
            Criteria = lr => lr.EmployeeId == employeeId;
            AddInclude(lr => lr.Employee);
            AddInclude(lr => lr.Approver);
            ApplyOrderByDescending(lr => lr.CreatedAt);
        }
    }

    public class LeaveBalancesByEmployeeSpecification : BaseSpecification<LeaveBalance>
    {
        public LeaveBalancesByEmployeeSpecification(int employeeId)
        {
            Criteria = lb => lb.EmployeeId == employeeId;
            AddInclude(lb => lb.Employee);
            ApplyOrderBy(lb => lb.Year);
        }
    }

    public class ActivePayrollComponentsSpecification : BaseSpecification<PayrollComponent>
    {
        public ActivePayrollComponentsSpecification()
        {
            Criteria = pc => pc.IsActive;
            ApplyOrderBy(pc => pc.ComponentName);
        }
    }

    public class PayrollComponentsByTypeSpecification : BaseSpecification<PayrollComponent>
    {
        public PayrollComponentsByTypeSpecification(ComponentType componentType)
        {
            Criteria = pc => pc.ComponentType == componentType && pc.IsActive;
            ApplyOrderBy(pc => pc.ComponentName);
        }
    }

    public class PayrollEntriesByEmployeeSpecification : BaseSpecification<PayrollEntry>
    {
        public PayrollEntriesByEmployeeSpecification(int employeeId)
        {
            Criteria = pe => pe.EmployeeId == employeeId;
            AddInclude(pe => pe.Employee);
            AddInclude(pe => pe.PayrollPeriod);
            AddInclude(pe => pe.Component);
            ApplyOrderByDescending(pe => pe.CreatedAt);
        }
    }

    public class PayrollEntriesByPeriodSpecification : BaseSpecification<PayrollEntry>
    {
        public PayrollEntriesByPeriodSpecification(int periodId)
        {
            Criteria = pe => pe.PayrollPeriodId == periodId;
            AddInclude(pe => pe.Employee);
            AddInclude(pe => pe.Component);
            ApplyOrderBy(pe => pe.Employee.EmployeeNameAR);
        }
    }

    public class UnprocessedPayrollEntriesSpecification : BaseSpecification<PayrollEntry>
    {
        public UnprocessedPayrollEntriesSpecification()
        {
            Criteria = pe => !pe.IsProcessed;
            AddInclude(pe => pe.Employee);
            AddInclude(pe => pe.PayrollPeriod);
            AddInclude(pe => pe.Component);
            ApplyOrderBy(pe => pe.CreatedAt);
        }
    }

    public class OpenPayrollPeriodsSpecification : BaseSpecification<PayrollPeriod>
    {
        public OpenPayrollPeriodsSpecification()
        {
            Criteria = pp => !pp.IsClosed;
            ApplyOrderByDescending(pp => pp.StartDate);
        }
    }

    public class PerformanceReviewsByEmployeeSpecification : BaseSpecification<PerformanceReview>
    {
        public PerformanceReviewsByEmployeeSpecification(int employeeId)
        {
            Criteria = pr => pr.EmployeeId == employeeId;
            AddInclude(pr => pr.Employee);
            AddInclude(pr => pr.Reviewer);
            AddInclude(pr => pr.Period);
            ApplyOrderByDescending(pr => pr.ReviewDate);
        }
    }

    // Inventory Specifications
    public class InventoryBatchesByItemSpecification : BaseSpecification<InventoryBatch>
    {
        public InventoryBatchesByItemSpecification(int inventoryItemId)
        {
            Criteria = b => b.InventoryItemId == inventoryItemId;
            AddInclude(b => b.Item);
            ApplyOrderByDescending(b => b.CreatedAt);
        }
    }

    public class ExpiredInventoryBatchesSpecification : BaseSpecification<InventoryBatch>
    {
        public ExpiredInventoryBatchesSpecification()
        {
            Criteria = b => b.ExpiryDate < DateTime.UtcNow;
            AddInclude(b => b.Item);
            ApplyOrderBy(b => b.ExpiryDate);
        }
    }

    public class ExpiringInventoryBatchesSpecification : BaseSpecification<InventoryBatch>
    {
        public ExpiringInventoryBatchesSpecification(DateTime expiryThreshold)
        {
            Criteria = b => b.ExpiryDate >= DateTime.UtcNow && b.ExpiryDate <= expiryThreshold;
            AddInclude(b => b.Item);
            ApplyOrderBy(b => b.ExpiryDate);
        }
    }

    public class InventoryCostLayersByItemSpecification : BaseSpecification<InventoryCostLayer>
    {
        public InventoryCostLayersByItemSpecification(int inventoryItemId)
        {
            Criteria = cl => cl.InventoryItemId == inventoryItemId;
            AddInclude(cl => cl.Item);
            ApplyOrderByDescending(cl => cl.TransactionDate);
        }
    }

    public class SlowMovingInventoryBatchesSpecification : BaseSpecification<InventoryBatch>
    {
        public SlowMovingInventoryBatchesSpecification(DateTime thresholdDate)
        {
            Criteria = b => b.CreatedAt < thresholdDate && b.Quantity > 0;
            AddInclude(b => b.Item);
            ApplyOrderBy(b => b.CreatedAt);
        }
    }

    public class InventoryTransactionsByItemSpecification : BaseSpecification<InventoryTransaction>
    {
        public InventoryTransactionsByItemSpecification(int itemId)
        {
            Criteria = t => t.ItemId == itemId;
            AddInclude(t => t.Item);
            AddInclude(t => t.Project);
            ApplyOrderByDescending(t => t.TransactionDate);
        }
    }
}
