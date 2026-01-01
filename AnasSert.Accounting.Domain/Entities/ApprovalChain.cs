using System;
using AnasSert.Accounting.Domain.Common;

namespace AnasSert.Accounting.Domain.Entities
{
    public enum ApprovalStatus
    {
        Pending,
        Approved,
        Rejected,
        Returned
    }

    public class ApprovalChain : BaseEntity
    {
        public int PaymentOrderId { get; set; }
        public PaymentOrder? PaymentOrder { get; set; }

        // Legacy properties for backward compatibility
        public string Action { get; set; } = string.Empty;
        public string ActionBy { get; set; } = string.Empty;
        public DateTime ActionDate { get; set; }

        public int ApproverId { get; set; }
        public int ApprovalLevel { get; set; }
        public ApprovalStatus ApprovalStatus { get; set; }
        public string? Comments { get; set; }
        public DateTime? ApprovedDate { get; set; }
    }
}
