using System;
using System.Collections.Generic;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.DTOs
{
    public class PaymentOrderDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public int? SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public int CompanyId { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string? BankAccount { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Description { get; set; }
        public PaymentStatus Status { get; set; }
        public int? JournalId { get; set; }
        public IReadOnlyList<ApprovalChainDto> ApprovalHistory { get; set; } = new List<ApprovalChainDto>();
    }

    public class CreatePaymentOrderDto
    {
        public string OrderNumber { get; set; } = string.Empty;
        public int? SupplierId { get; set; }
        public int? CustomerId { get; set; }
        public int CompanyId { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string? BankAccount { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Description { get; set; }
    }

    public class UpdatePaymentOrderDto : CreatePaymentOrderDto { }

    public class ApprovalChainDto
    {
        public int Id { get; set; }
        public int PaymentOrderId { get; set; }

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
