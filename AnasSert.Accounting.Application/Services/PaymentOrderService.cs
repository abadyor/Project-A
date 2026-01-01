using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AnasSert.Accounting.Application.Services
{
    public interface IPaymentOrderService : IGenericService<PaymentOrder, PaymentOrderDto, CreatePaymentOrderDto, UpdatePaymentOrderDto>
    {
        Task SubmitForApprovalAsync(int id, string submittedBy);
        Task ApproveAsync(int id, string approvedBy);
        Task RejectAsync(int id, string rejectedBy);
        Task ExecutePaymentAsync(int id, string executedBy);
        Task CancelAsync(int id, string cancelledBy);
        Task<GeneralJournalDto> GenerateJournalAsync(int id, string createdBy);
        Task<IReadOnlyList<ApprovalChainDto>> GetApprovalHistoryAsync(int id);
    }

    public class PaymentOrderService : IPaymentOrderService
    {
        private readonly IAsyncRepository<PaymentOrder> _repository;
        private readonly IAsyncRepository<ApprovalChain> _approvalRepository;
        private readonly IAsyncRepository<GeneralJournal> _journalRepository;
        private readonly IAsyncRepository<EntryDetail> _entryDetailRepository;
        private readonly IGeneralJournalService _journalService;
        private readonly IUnitOfWork _unitOfWork;

        public PaymentOrderService(
            IAsyncRepository<PaymentOrder> repository,
            IAsyncRepository<ApprovalChain> approvalRepository,
            IAsyncRepository<GeneralJournal> journalRepository,
            IAsyncRepository<EntryDetail> entryDetailRepository,
            IGeneralJournalService journalService,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _approvalRepository = approvalRepository;
            _journalRepository = journalRepository;
            _entryDetailRepository = entryDetailRepository;
            _journalService = journalService;
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<PaymentOrderDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            var dtos = new List<PaymentOrderDto>();

            foreach (var entity in entities)
            {
                var dto = MapToDto(entity);
                dto.ApprovalHistory = await GetApprovalHistoryAsync(entity.Id);
                dtos.Add(dto);
            }

            return dtos;
        }

        public async Task<PaymentOrderDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return null;

            var dto = MapToDto(entity);
            dto.ApprovalHistory = await GetApprovalHistoryAsync(id);
            return dto;
        }

        private PaymentOrderDto MapToDto(PaymentOrder entity)
        {
            return new PaymentOrderDto
            {
                Id = entity.Id,
                OrderNumber = entity.OrderNumber,
                SupplierId = entity.SupplierId,
                SupplierName = entity.Supplier?.SupplierName,
                CustomerId = entity.CustomerId,
                CustomerName = entity.Customer?.CustomerName,
                CompanyId = entity.CompanyId,
                PaymentDate = entity.PaymentDate,
                PaymentMethod = entity.PaymentMethod,
                BankAccount = entity.BankAccount,
                TotalAmount = entity.TotalAmount,
                Description = entity.Description,
                Status = entity.PaymentStatus, // Changed from Status to PaymentStatus
                JournalId = entity.JournalId
            };
        }


        public async Task<PaymentOrderDto> CreateAsync(CreatePaymentOrderDto createDto, string createdBy)
        {
            var entity = new PaymentOrder
            {
                OrderNumber = createDto.OrderNumber,
                SupplierId = createDto.SupplierId,
                CustomerId = createDto.CustomerId,
                CompanyId = createDto.CompanyId,
                PaymentDate = createDto.PaymentDate,
                PaymentMethod = createDto.PaymentMethod,
                BankAccount = createDto.BankAccount,
                TotalAmount = createDto.TotalAmount,
                Description = createDto.Description,
                PaymentStatus = PaymentStatus.Draft,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow // Changed from CreatedDate to CreatedAt
            };

            await _repository.AddAsync(entity);

            // Create initial approval chain record
            var approval = new ApprovalChain
            {
                PaymentOrderId = entity.Id,
                Action = "Created",
                ActionBy = createdBy,
                ActionDate = DateTime.UtcNow,
                Comments = "Payment order created"
            };
            await _approvalRepository.AddAsync(approval);

            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to create payment order");
        }

        public async Task UpdateAsync(int id, UpdatePaymentOrderDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.PaymentStatus == PaymentStatus.Draft)
            {
                entity.OrderNumber = updateDto.OrderNumber;
                entity.SupplierId = updateDto.SupplierId;
                entity.CustomerId = updateDto.CustomerId;
                entity.PaymentDate = updateDto.PaymentDate;
                entity.PaymentMethod = updateDto.PaymentMethod;
                entity.BankAccount = updateDto.BankAccount;
                entity.TotalAmount = updateDto.TotalAmount;
                entity.Description = updateDto.Description;
                entity.LastModifiedBy = modifiedBy;
                entity.LastModifiedAt = DateTime.UtcNow; // Changed from LastModifiedDate to LastModifiedAt

                await _repository.UpdateAsync(entity);
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.PaymentStatus == PaymentStatus.Draft)
            {
                await _repository.DeleteAsync(entity);
            }
        }

        public async Task SubmitForApprovalAsync(int id, string submittedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.PaymentStatus == PaymentStatus.Draft)
            {
                entity.PaymentStatus = PaymentStatus.PendingApproval;
                entity.LastModifiedBy = submittedBy;
                entity.LastModifiedAt = DateTime.UtcNow; // Changed from LastModifiedDate to LastModifiedAt

                await _repository.UpdateAsync(entity);

                // Add approval record
                var approval = new ApprovalChain
                {
                    PaymentOrderId = id,
                    Action = "Submitted",
                    ActionBy = submittedBy,
                    ActionDate = DateTime.UtcNow,
                    Comments = "Payment order submitted for approval"
                };
                await _approvalRepository.AddAsync(approval);
            }
        }

        public async Task ApproveAsync(int id, string approvedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.PaymentStatus == PaymentStatus.PendingApproval)
            {
                entity.PaymentStatus = PaymentStatus.Approved;
                entity.LastModifiedBy = approvedBy;
                entity.LastModifiedAt = DateTime.UtcNow; // Changed from LastModifiedDate to LastModifiedAt

                await _repository.UpdateAsync(entity);

                // Add approval record
                var approval = new ApprovalChain
                {
                    PaymentOrderId = id,
                    Action = "Approved",
                    ActionBy = approvedBy,
                    ActionDate = DateTime.UtcNow,
                    Comments = "Payment order approved"
                };
                await _approvalRepository.AddAsync(approval);
            }
        }

        public async Task RejectAsync(int id, string rejectedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.PaymentStatus == PaymentStatus.PendingApproval)
            {
                entity.PaymentStatus = PaymentStatus.Rejected;
                entity.LastModifiedBy = rejectedBy;
                entity.LastModifiedAt = DateTime.UtcNow; // Changed from LastModifiedDate to LastModifiedAt

                await _repository.UpdateAsync(entity);

                // Add approval record
                var approval = new ApprovalChain
                {
                    PaymentOrderId = id,
                    Action = "Rejected",
                    ActionBy = rejectedBy,
                    ActionDate = DateTime.UtcNow,
                    Comments = "Payment order rejected"
                };
                await _approvalRepository.AddAsync(approval);
            }
        }

        public async Task ExecutePaymentAsync(int id, string executedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.PaymentStatus == PaymentStatus.Approved)
            {
                entity.PaymentStatus = PaymentStatus.Paid;
                entity.LastModifiedBy = executedBy;
                entity.LastModifiedAt = DateTime.UtcNow; // Changed from LastModifiedDate to LastModifiedAt

                await _repository.UpdateAsync(entity);

                // Add approval record
                var approval = new ApprovalChain
                {
                    PaymentOrderId = id,
                    Action = "Executed",
                    ActionBy = executedBy,
                    ActionDate = DateTime.UtcNow,
                    Comments = "Payment executed"
                };
                await _approvalRepository.AddAsync(approval);
            }
        }

        public async Task CancelAsync(int id, string cancelledBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.PaymentStatus != PaymentStatus.Paid)
            {
                entity.PaymentStatus = PaymentStatus.Cancelled;
                entity.LastModifiedBy = cancelledBy;
                entity.LastModifiedAt = DateTime.UtcNow; // Changed from LastModifiedDate to LastModifiedAt

                await _repository.UpdateAsync(entity);

                // Add approval record
                var approval = new ApprovalChain
                {
                    PaymentOrderId = id,
                    Action = "Cancelled",
                    ActionBy = cancelledBy,
                    ActionDate = DateTime.UtcNow,
                    Comments = "Payment order cancelled"
                };
                await _approvalRepository.AddAsync(approval);
            }
        }

        public async Task<GeneralJournalDto> GenerateJournalAsync(int id, string createdBy)
        {
            var paymentOrder = await _repository.GetByIdAsync(id);
            if (paymentOrder == null) throw new Exception("Payment order not found");

            if (paymentOrder.JournalId.HasValue)
                throw new Exception("Journal already exists for this payment order");

            // Create journal entry for the payment
            var createJournalDto = new CreateGeneralJournalDto
            {
                JournalNumber = $"PAY-{paymentOrder.OrderNumber}",
                JournalDate = paymentOrder.PaymentDate,
                CompanyId = paymentOrder.CompanyId,
                Description = $"أمر دفع رقم {paymentOrder.OrderNumber}",
                Type = JournalType.General,
                ReferenceNumber = paymentOrder.OrderNumber,
                EntryDetails = new List<CreateEntryDetailDto>
                {
                    // Debit: Supplier/Customer account
                    new CreateEntryDetailDto
                    {
                        AccountId = paymentOrder.SupplierId.HasValue ? 2001 : 1001, // AP or AR
                        DebitAmount = paymentOrder.TotalAmount,
                        CreditAmount = 0,
                        Description = $"مدين {paymentOrder.Supplier?.SupplierName ?? paymentOrder.Customer?.CustomerName} - أمر دفع {paymentOrder.OrderNumber}"
                    },
                    // Credit: Bank/Cash account
                    new CreateEntryDetailDto
                    {
                        AccountId = 1101, // Bank account
                        DebitAmount = 0,
                        CreditAmount = paymentOrder.TotalAmount,
                        Description = $"دائن البنك - أمر دفع {paymentOrder.OrderNumber}"
                    }
                }
            };

            var journal = await _journalService.CreateAsync(createJournalDto, createdBy);

            // Link journal to payment order
            paymentOrder.JournalId = journal.Id;
            await _repository.UpdateAsync(paymentOrder);

            return journal;
        }

        public async Task<IReadOnlyList<ApprovalChainDto>> GetApprovalHistoryAsync(int id)
        {
            var approvals = await _approvalRepository.ListAllAsync();
            return approvals
                .Where(a => a.PaymentOrderId == id)
                .OrderBy(a => a.ActionDate)
                .Select(a => new ApprovalChainDto
                {
                    Id = a.Id,
                    PaymentOrderId = a.PaymentOrderId,
                    Action = a.Action,
                    ActionBy = a.ActionBy,
                    ActionDate = a.ActionDate,
                    ApproverId = a.ApproverId,
                    ApprovalLevel = a.ApprovalLevel,
                    ApprovalStatus = a.ApprovalStatus,
                    Comments = a.Comments,
                    ApprovedDate = a.ApprovedDate
                })
                .ToList();
        }
    }
}