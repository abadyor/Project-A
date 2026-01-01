using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Services
{
    public interface IPaymentInvoicingService
    {
        Task<IntercompanyInvoiceDto> CreateIntercompanyInvoiceAsync(CreateIntercompanyInvoiceDto invoiceDto);
        Task<PaymentOrderDto> CreatePaymentOrderAsync(CreatePaymentOrderDto orderDto);
        Task<ApprovalChainDto> ApprovePaymentOrderAsync(int orderId, int approverId, string comments);
    }

    public class PaymentInvoicingService : IPaymentInvoicingService
    {
        private readonly IAsyncRepository<IntercompanyInvoice> _intercompanyRepository;
        private readonly IAsyncRepository<PaymentOrder> _paymentOrderRepository;
        private readonly IAsyncRepository<ApprovalChain> _approvalChainRepository;

        public PaymentInvoicingService(
            IAsyncRepository<IntercompanyInvoice> intercompanyRepository,
            IAsyncRepository<PaymentOrder> paymentOrderRepository,
            IAsyncRepository<ApprovalChain> approvalChainRepository)
        {
            _intercompanyRepository = intercompanyRepository;
            _paymentOrderRepository = paymentOrderRepository;
            _approvalChainRepository = approvalChainRepository;
        }

        public async Task<IntercompanyInvoiceDto> CreateIntercompanyInvoiceAsync(CreateIntercompanyInvoiceDto invoiceDto)
        {
            var entity = new IntercompanyInvoice
            {
                InvoiceNumber = invoiceDto.InvoiceNumber,
                FromCompanyId = invoiceDto.FromCompanyId,
                ToCompanyId = invoiceDto.ToCompanyId,
                InvoiceDate = invoiceDto.InvoiceDate,
                DueDate = invoiceDto.DueDate,
                TotalAmount = invoiceDto.TotalAmount,
                Description = invoiceDto.Description,
                InvoiceStatus = IntercompanyInvoiceStatus.Draft,
                ProjectId = invoiceDto.ProjectId
            };

            await _intercompanyRepository.AddAsync(entity);
            return MapToIntercompanyInvoiceDto(entity);
        }

        public async Task<PaymentOrderDto> CreatePaymentOrderAsync(CreatePaymentOrderDto orderDto)
        {
            var entity = new PaymentOrder
            {
                OrderNumber = orderDto.OrderNumber,
                SupplierId = orderDto.SupplierId,
                CustomerId = orderDto.CustomerId,
                CompanyId = orderDto.CompanyId,
                PaymentDate = orderDto.PaymentDate,
                PaymentMethod = orderDto.PaymentMethod,
                BankAccount = orderDto.BankAccount,
                TotalAmount = orderDto.TotalAmount,
                Description = orderDto.Description,
                PaymentStatus = PaymentStatus.Draft
            };

            await _paymentOrderRepository.AddAsync(entity);
            return MapToPaymentOrderDto(entity);
        }

        public async Task<ApprovalChainDto> ApprovePaymentOrderAsync(int orderId, int approverId, string comments)
        {
            var order = await _paymentOrderRepository.GetByIdAsync(orderId);
            if (order == null) return null!;

            var approval = new ApprovalChain
            {
                PaymentOrderId = orderId,
                ApproverId = approverId,
                ApprovalLevel = 1, // Simplified for now
                ApprovalStatus = ApprovalStatus.Approved,
                Comments = comments,
                ApprovedDate = System.DateTime.UtcNow
            };

            await _approvalChainRepository.AddAsync(approval);

            order.PaymentStatus = PaymentStatus.Approved;
            await _paymentOrderRepository.UpdateAsync(order);

            return MapToApprovalChainDto(approval);
        }

        private IntercompanyInvoiceDto MapToIntercompanyInvoiceDto(IntercompanyInvoice e)
        {
            return new IntercompanyInvoiceDto
            {
                Id = e.Id,
                InvoiceNumber = e.InvoiceNumber,
                FromCompanyId = e.FromCompanyId,
                ToCompanyId = e.ToCompanyId,
                InvoiceDate = e.InvoiceDate,
                DueDate = e.DueDate,
                TotalAmount = e.TotalAmount,
                Description = e.Description,
                InvoiceStatus = e.InvoiceStatus,
                JournalId = e.JournalId,
                ProjectId = e.ProjectId
            };
        }

        private PaymentOrderDto MapToPaymentOrderDto(PaymentOrder e)
        {
            return new PaymentOrderDto
            {
                Id = e.Id,
                OrderNumber = e.OrderNumber,
                SupplierId = e.SupplierId,
                CustomerId = e.CustomerId,
                CompanyId = e.CompanyId,
                PaymentDate = e.PaymentDate,
                PaymentMethod = e.PaymentMethod,
                BankAccount = e.BankAccount,
                TotalAmount = e.TotalAmount,
                Description = e.Description,
                Status = e.PaymentStatus,
                JournalId = e.JournalId
            };
        }

        private ApprovalChainDto MapToApprovalChainDto(ApprovalChain e)
        {
            return new ApprovalChainDto
            {
                Id = e.Id,
                PaymentOrderId = e.PaymentOrderId,
                ApproverId = e.ApproverId,
                ApprovalLevel = e.ApprovalLevel,
                ApprovalStatus = e.ApprovalStatus,
                Comments = e.Comments,
                ApprovedDate = e.ApprovedDate
            };
        }
    }
}
