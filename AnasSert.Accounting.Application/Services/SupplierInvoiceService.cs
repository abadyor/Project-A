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
    public interface ISupplierInvoiceService : IGenericService<SupplierInvoice, SupplierInvoiceDto, CreateSupplierInvoiceDto, UpdateSupplierInvoiceDto>
    {
        Task<SupplierInvoiceDto> CreateAsync(CreateSupplierInvoiceDto createDto, string createdBy);
        Task UpdateAsync(int id, UpdateSupplierInvoiceDto updateDto, string modifiedBy);
        Task ReceiveAsync(int id, string receivedBy);
        Task RecordPaymentAsync(int id, PaymentRecordDto paymentDto, string recordedBy);
        Task CancelAsync(int id, string cancelledBy);
        Task MarkOverdueAsync(int id, string markedBy);
        Task<IReadOnlyList<PaymentRecordDto>> GetPaymentHistoryAsync(int id);
        Task<GeneralJournalDto> GenerateJournalAsync(int id, string createdBy);
    }

    public class SupplierInvoiceService : ISupplierInvoiceService
    {
        private readonly IAsyncRepository<SupplierInvoice> _repository;
        private readonly IAsyncRepository<GeneralJournal> _journalRepository;
        private readonly IAsyncRepository<EntryDetail> _entryDetailRepository;
        private readonly IGeneralJournalService _journalService;
        private readonly IUnitOfWork _unitOfWork;

        public SupplierInvoiceService(
            IAsyncRepository<SupplierInvoice> repository,
            IAsyncRepository<GeneralJournal> journalRepository,
            IAsyncRepository<EntryDetail> entryDetailRepository,
            IGeneralJournalService journalService,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _journalRepository = journalRepository;
            _entryDetailRepository = entryDetailRepository;
            _journalService = journalService;
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<SupplierInvoiceDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            return entities.Select(e => new SupplierInvoiceDto
            {
                Id = e.Id,
                InvoiceNumber = e.InvoiceNumber,
                SupplierId = e.SupplierId,
                SupplierName = e.Supplier?.SupplierName ?? string.Empty,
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

        public async Task<SupplierInvoiceDto?> GetByIdAsync(int id)
        {
            var e = await _repository.GetByIdAsync(id);
            if (e == null) return null;

            return new SupplierInvoiceDto
            {
                Id = e.Id,
                InvoiceNumber = e.InvoiceNumber,
                SupplierId = e.SupplierId,
                SupplierName = e.Supplier?.SupplierName ?? string.Empty,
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

        public async Task<SupplierInvoiceDto> CreateAsync(CreateSupplierInvoiceDto createDto, string createdBy)
        {
            var entity = new SupplierInvoice
            {
                InvoiceNumber = createDto.InvoiceNumber,
                SupplierId = createDto.SupplierId,
                ProjectId = createDto.ProjectId,
                CompanyId = createDto.CompanyId,
                InvoiceDate = createDto.InvoiceDate,
                DueDate = createDto.DueDate,
                TotalAmount = createDto.TotalAmount,
                Type = createDto.Type,
                PaymentTerms = createDto.PaymentTerms,
                Status = SupplierInvoiceStatus.Draft,
                NetAmount = createDto.TotalAmount, // Simplified calculation
                BalanceAmount = createDto.TotalAmount,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);

            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to create supplier invoice");
        }

        public async Task UpdateAsync(int id, UpdateSupplierInvoiceDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == SupplierInvoiceStatus.Draft)
            {
                entity.InvoiceNumber = updateDto.InvoiceNumber;
                entity.SupplierId = updateDto.SupplierId;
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
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == SupplierInvoiceStatus.Draft)
            {
                await _repository.DeleteAsync(entity);
            }
        }

        public async Task ReceiveAsync(int id, string receivedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == SupplierInvoiceStatus.Draft)
            {
                entity.Status = SupplierInvoiceStatus.Received;
                entity.LastModifiedBy = receivedBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(entity);
            }
        }

        public async Task RecordPaymentAsync(int id, PaymentRecordDto paymentDto, string recordedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status != SupplierInvoiceStatus.Cancelled)
            {
                entity.PaidAmount += paymentDto.PaymentAmount;
                entity.BalanceAmount = entity.NetAmount - entity.PaidAmount;

                if (entity.BalanceAmount <= 0)
                    entity.Status = SupplierInvoiceStatus.Paid;
                else if (entity.BalanceAmount < entity.NetAmount)
                    entity.Status = SupplierInvoiceStatus.PartiallyPaid;

                entity.LastModifiedBy = recordedBy;
                entity.LastModifiedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(entity);
            }
        }

        public async Task CancelAsync(int id, string cancelledBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status != SupplierInvoiceStatus.Paid)
            {
                entity.Status = SupplierInvoiceStatus.Cancelled;
                entity.LastModifiedBy = cancelledBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(entity);
            }
        }

        public async Task MarkOverdueAsync(int id, string markedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null && entity.Status == SupplierInvoiceStatus.Received && entity.DueDate < DateTime.UtcNow)
            {
                entity.Status = SupplierInvoiceStatus.Overdue;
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
            var invoice = await _repository.GetByIdAsync(id);
            if (invoice == null) throw new Exception("Supplier invoice not found");

            if (invoice.JournalId.HasValue)
                throw new Exception("Journal already exists for this supplier invoice");

            // Create journal entry for the supplier invoice
            var createJournalDto = new CreateGeneralJournalDto
            {
                JournalNumber = $"SUP-INV-{invoice.InvoiceNumber}",
                JournalDate = invoice.InvoiceDate,
                CompanyId = invoice.CompanyId,
                Description = $"فاتورة مورد رقم {invoice.InvoiceNumber}",
                Type = JournalType.General,
                ReferenceNumber = invoice.InvoiceNumber,
                EntryDetails = new List<CreateEntryDetailDto>
                {
                    // Debit: Expense/Purchase account
                    new CreateEntryDetailDto
                    {
                        AccountId = 5001, // Purchase/expense account
                        DebitAmount = invoice.NetAmount - invoice.TaxAmount,
                        CreditAmount = 0,
                        Description = $"مشتريات/مصروفات - فاتورة مورد {invoice.InvoiceNumber}"
                    },
                    // Debit: VAT input
                    new CreateEntryDetailDto
                    {
                        AccountId = 1501, // VAT input account
                        DebitAmount = invoice.TaxAmount,
                        CreditAmount = 0,
                        Description = $"ضريبة القيمة المضافة المدخلة - فاتورة {invoice.InvoiceNumber}"
                    },
                    // Credit: Supplier Account
                    new CreateEntryDetailDto
                    {
                        AccountId = 2001, // Accounts payable
                        DebitAmount = 0,
                        CreditAmount = invoice.NetAmount,
                        Description = $"دائنون تجاريون - فاتورة مورد {invoice.InvoiceNumber}"
                    }
                }
            };

            var journal = await _journalService.CreateAsync(createJournalDto, createdBy);

            // Link journal to invoice
            invoice.JournalId = journal.Id;
            await _repository.UpdateAsync(invoice);

            return journal;
        }
    }
}
