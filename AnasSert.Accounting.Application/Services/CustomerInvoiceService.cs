using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore;

namespace AnasSert.Accounting.Application.Services
{
    public interface ICustomerInvoiceService : IGenericService<CustomerInvoice, CustomerInvoiceDto, CreateCustomerInvoiceDto, UpdateCustomerInvoiceDto>
    {
        Task<CustomerInvoiceDto> CreateAsync(CreateCustomerInvoiceDto createDto, string createdBy);
        Task UpdateAsync(int id, UpdateCustomerInvoiceDto updateDto, string modifiedBy);
        Task IssueAsync(int id, string issuedBy);
        Task RecordPaymentAsync(int id, PaymentRecordDto paymentDto, string recordedBy);
        Task CancelAsync(int id, string cancelledBy);
        Task MarkOverdueAsync(int id, string markedBy);
        Task<IReadOnlyList<PaymentRecordDto>> GetPaymentHistoryAsync(int id);
        Task<GeneralJournalDto> GenerateJournalAsync(int id, string createdBy);
    }

    public class CustomerInvoiceService(
            IAsyncRepository<CustomerInvoice> repository,
            IAsyncRepository<GeneralJournal> journalRepository,
            IAsyncRepository<EntryDetail> entryDetailRepository,
            IGeneralJournalService journalService,
        IUnitOfWork unitOfWork) : ICustomerInvoiceService
        {
        private readonly IAsyncRepository<CustomerInvoice> _repository = repository;
        private readonly IAsyncRepository<GeneralJournal> _journalRepository = journalRepository;
        private readonly IAsyncRepository<EntryDetail> _entryDetailRepository = entryDetailRepository;
        private readonly IGeneralJournalService _journalService = journalService;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        // Explicit implementation for IGenericService.CreateAsync
        async Task<CustomerInvoiceDto> IGenericService<CustomerInvoice, CustomerInvoiceDto, CreateCustomerInvoiceDto, UpdateCustomerInvoiceDto>.CreateAsync(CreateCustomerInvoiceDto createDto, string createdBy)
        {
            return await CreateAsync(createDto, createdBy);
        }

        // Explicit implementation for IGenericService.UpdateAsync
        async Task IGenericService<CustomerInvoice, CustomerInvoiceDto, CreateCustomerInvoiceDto, UpdateCustomerInvoiceDto>.UpdateAsync(int id, UpdateCustomerInvoiceDto updateDto, string modifiedBy)
        {
            await UpdateAsync(id, updateDto, modifiedBy);
        }

        public async Task<IReadOnlyList<CustomerInvoiceDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            return entities.Select(e => new CustomerInvoiceDto()
            {
                Id = e.Id,
                InvoiceNumber = e.InvoiceNumber,
                CustomerId = e.CustomerId,
                CustomerName = e.Customer?.CustomerName ?? string.Empty,
                ProjectId = e.ProjectId,
                InvoiceDate = e.InvoiceDate,
                DueDate = e.DueDate,
                TotalAmount = e.TotalAmount,
                TaxAmount = e.TaxAmount,
                DiscountAmount = e.DiscountAmount,
                NetAmount = e.NetAmount,
                PaidAmount = e.PaidAmount,
                BalanceAmount = e.BalanceAmount,
                Status = e.Status,
                Type = e.Type
            }).ToList();
        }

        public async Task<CustomerInvoiceDto?> GetByIdAsync(int id)
        {
            if (await _repository.GetByIdAsync(id) is not { } e) return null;

            return new CustomerInvoiceDto()
            {
                Id = e.Id,
                InvoiceNumber = e.InvoiceNumber,
                CustomerId = e.CustomerId,
                CustomerName = e.Customer?.CustomerName ?? string.Empty,
                ProjectId = e.ProjectId,
                InvoiceDate = e.InvoiceDate,
                DueDate = e.DueDate,
                TotalAmount = e.TotalAmount,
                TaxAmount = e.TaxAmount,
                DiscountAmount = e.DiscountAmount,
                NetAmount = e.NetAmount,
                PaidAmount = e.PaidAmount,
                BalanceAmount = e.BalanceAmount,
                Status = e.Status,
                Type = e.Type
            };
        }

        public async Task<CustomerInvoiceDto> CreateAsync(CreateCustomerInvoiceDto createDto, string createdBy)
        {
            var entity = new CustomerInvoice()
            {
                InvoiceNumber = createDto.InvoiceNumber,
                CustomerId = createDto.CustomerId,
                ProjectId = createDto.ProjectId,
                CompanyId = createDto.CompanyId,
                InvoiceDate = createDto.InvoiceDate,
                DueDate = createDto.DueDate,
                TotalAmount = createDto.TotalAmount,
                Type = createDto.Type,
                PaymentTerms = createDto.PaymentTerms,
                Status = InvoiceStatus.Draft,
                NetAmount = createDto.TotalAmount, // Simplified calculation
                BalanceAmount = createDto.TotalAmount,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);

            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to create invoice");
        }

        public async Task UpdateAsync(int id, UpdateCustomerInvoiceDto updateDto, string modifiedBy)
        {
            if (await _repository.GetByIdAsync(id) is { Status: InvoiceStatus.Draft } entity)
            {
                entity.InvoiceNumber = updateDto.InvoiceNumber;
                entity.CustomerId = updateDto.CustomerId;
                entity.ProjectId = updateDto.ProjectId;
                entity.InvoiceDate = updateDto.InvoiceDate;
                entity.DueDate = updateDto.DueDate;
                entity.TotalAmount = updateDto.TotalAmount;
                entity.Type = updateDto.Type;
                entity.PaymentTerms = updateDto.PaymentTerms;
                entity.LastModifiedBy = modifiedBy;
                entity.LastModifiedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(entity);
            }
        }

        public async Task DeleteAsync(int id)
        {
            if (await _repository.GetByIdAsync(id) is { Status: InvoiceStatus.Draft } entity)
            {
                await _repository.DeleteAsync(entity);
            }
        }

        public async Task IssueAsync(int id, string issuedBy)
        {
            if (await _repository.GetByIdAsync(id) is { Status: InvoiceStatus.Draft } entity)
            {
                entity.Status = InvoiceStatus.Issued;
                entity.LastModifiedBy = issuedBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(entity);
            }
        }

        public async Task RecordPaymentAsync(int id, PaymentRecordDto paymentDto, string recordedBy)
        {
            if (await _repository.GetByIdAsync(id) is { Status: not InvoiceStatus.Cancelled } entity)
            {
                entity.PaidAmount += paymentDto.PaymentAmount;
                entity.BalanceAmount = entity.NetAmount - entity.PaidAmount;

                if (entity.BalanceAmount <= 0)
                    entity.Status = InvoiceStatus.Paid;
                else if (entity.BalanceAmount < entity.NetAmount)
                    entity.Status = InvoiceStatus.PartiallyPaid;

                entity.LastModifiedBy = recordedBy;
                entity.LastModifiedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(entity);
            }
        }

        public async Task CancelAsync(int id, string cancelledBy)
        {
            if (await _repository.GetByIdAsync(id) is { Status: not InvoiceStatus.Paid } entity)
            {
                entity.Status = InvoiceStatus.Cancelled;
                entity.LastModifiedBy = cancelledBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(entity);
            }
        }

        public async Task MarkOverdueAsync(int id, string markedBy)
        {
            if (await _repository.GetByIdAsync(id) is { Status: InvoiceStatus.Issued, DueDate: var dueDate } entity
                && dueDate < DateTime.UtcNow)
            {
                entity.Status = InvoiceStatus.Overdue;
                entity.LastModifiedBy = markedBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(entity);
            }
        }

        public async Task<IReadOnlyList<PaymentRecordDto>> GetPaymentHistoryAsync(int id)
        {
            // This would typically query a payment history table
            // For now, returning empty list as placeholder
            return new List<PaymentRecordDto>();
        }

        public async Task<GeneralJournalDto> GenerateJournalAsync(int id, string createdBy)
        {
            if (await _repository.GetByIdAsync(id) is not { } invoice)
                throw new Exception("Invoice not found");

            if (invoice.JournalId.HasValue)
                throw new Exception("Journal already exists for this invoice");

            // Create journal entry for the invoice
            var entryDetails = new List<CreateEntryDetailDto>
                {
                    // Debit: Customer Account
                new()
                    {
                        AccountId = 1001, // Should be customer's receivable account
                        DebitAmount = invoice.NetAmount,
                        CreditAmount = 0,
                        Description = $"فاتورة مبيعات رقم {invoice.InvoiceNumber}"
                    },
                    // Credit: Sales Revenue
                new()
                    {
                        AccountId = 4001, // Sales revenue account
                        DebitAmount = 0,
                        CreditAmount = invoice.NetAmount - invoice.TaxAmount,
                        Description = $"إيرادات المبيعات - فاتورة {invoice.InvoiceNumber}"
                }
            };

            // Add tax entry if applicable
            if (invoice.TaxAmount > 0)
            {
                entryDetails.Add(new()
                {
                    AccountId = 2001, // VAT payable account
                    DebitAmount = 0,
                    CreditAmount = invoice.TaxAmount,
                    Description = $"ضريبة القيمة المضافة - فاتورة {invoice.InvoiceNumber}"
                });
            }

            var createJournalDto = new CreateGeneralJournalDto
            {
                JournalNumber = $"INV-{invoice.InvoiceNumber}",
                JournalDate = invoice.InvoiceDate,
                CompanyId = invoice.CompanyId,
                Description = $"فاتورة مبيعات رقم {invoice.InvoiceNumber}",
                Type = JournalType.General,
                ReferenceNumber = invoice.InvoiceNumber,
                EntryDetails = entryDetails
            };

            var journal = await _journalService.CreateAsync(createJournalDto, createdBy);

            // Link journal to invoice
            invoice.JournalId = journal.Id;
            await _repository.UpdateAsync(invoice);

            return journal;
        }
    }
}
