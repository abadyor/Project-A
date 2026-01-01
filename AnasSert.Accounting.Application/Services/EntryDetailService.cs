using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using AnasSert.Accounting.Application.DTOs;

namespace AnasSert.Accounting.Application.Services
{
    public class EntryDetailService
    {
        private readonly IAsyncRepository<EntryDetail> _repository;

        public EntryDetailService(IAsyncRepository<EntryDetail> repository)
        {
            _repository = repository;
        }

        public async Task<List<EntryDetailDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            return entities.Select(e => MapToDto(e)).ToList();
        }

        public async Task<EntryDetailDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity != null ? MapToDto(entity) : null;
        }

        public async Task<EntryDetailDto> CreateAsync(CreateEntryDetailDto createDto, string createdBy)
        {
            var entity = new EntryDetail
            {
                JournalId = createDto.JournalId,
                AccountId = createDto.AccountId,
                DebitAmount = createDto.DebitAmount,
                CreditAmount = createDto.CreditAmount,
                Description = createDto.Description ?? "",
                CostCenterId = createDto.CostCenterId,
                ProjectId = createDto.ProjectId,
                CustomerId = createDto.CustomerId,
                SupplierId = createDto.SupplierId,
                TaxAmount = createDto.TaxAmount,
                ReferenceNumber = createDto.ReferenceNumber ?? "",
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);
            return await GetByIdAsync(entity.Id) ?? throw new Exception("Failed to create entry detail");
        }

        public async Task UpdateAsync(int id, UpdateEntryDetailDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.DebitAmount = updateDto.DebitAmount;
                entity.CreditAmount = updateDto.CreditAmount;
                entity.Description = updateDto.Description ?? "";
                entity.CostCenterId = updateDto.CostCenterId;
                entity.ProjectId = updateDto.ProjectId;
                entity.CustomerId = updateDto.CustomerId;
                entity.SupplierId = updateDto.SupplierId;
                entity.TaxAmount = updateDto.TaxAmount;
                entity.ReferenceNumber = updateDto.ReferenceNumber ?? "";
                entity.LastModifiedBy = modifiedBy;
                entity.LastModifiedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(entity);
            }
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                await _repository.DeleteAsync(entity);
            }
        }

        public async Task<List<EntryDetailDto>> GetByJournalIdAsync(int journalId)
        {
            var entries = await _repository.ListAllAsync();
            return entries.Where(e => e.JournalId == journalId)
                         .Select(e => MapToDto(e))
                         .OrderBy(e => e.Id)
                         .ToList();
        }

        public async Task<List<EntryDetailDto>> GetByAccountIdAsync(int accountId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var entries = await _repository.ListAllAsync();
            var filtered = entries.Where(e => e.AccountId == accountId);

            return filtered.Select(e => MapToDto(e))
                          .OrderByDescending(e => e.CreatedAt)
                          .ToList();
        }

        public async Task<decimal> GetAccountBalanceAsync(int accountId, DateTime asOfDate)
        {
            var entries = await _repository.ListAllAsync();
            return entries.Where(e => e.AccountId == accountId && e.CreatedAt <= asOfDate)
                         .Sum(e => e.DebitAmount - e.CreditAmount);
        }

        public async Task<List<EntryDetailDto>> CreateBatchAsync(List<CreateEntryDetailDto> entries)
        {
            var entities = new List<EntryDetail>();
            foreach (var dto in entries)
            {
                var entity = new EntryDetail
                {
                    JournalId = dto.JournalId,
                    AccountId = dto.AccountId,
                    DebitAmount = dto.DebitAmount,
                    CreditAmount = dto.CreditAmount,
                    Description = dto.Description ?? "",
                    CostCenterId = dto.CostCenterId,
                    ProjectId = dto.ProjectId,
                    CustomerId = dto.CustomerId,
                    SupplierId = dto.SupplierId,
                    TaxAmount = dto.TaxAmount,
                    ReferenceNumber = dto.ReferenceNumber ?? "",
                    CreatedAt = DateTime.UtcNow
                };

                await _repository.AddAsync(entity);
                entities.Add(entity);
            }

            return entities.Select(e => MapToDto(e)).ToList();
        }

        public async Task UpdateBatchAsync(List<UpdateEntryDetailDto> entries)
        {
            // Implementation for batch updates would go here
        }

        public async Task<bool> ValidateEntryDetailsAsync(int journalId)
        {
            var entries = await GetByJournalIdAsync(journalId);
            return entries.Any();
        }

        public async Task<bool> CheckDebitCreditBalanceAsync(int journalId)
        {
            var entries = await _repository.ListAllAsync();
            var journalEntries = entries.Where(e => e.JournalId == journalId);

            var totalDebit = journalEntries.Sum(e => e.DebitAmount);
            var totalCredit = journalEntries.Sum(e => e.CreditAmount);

            return Math.Abs(totalDebit - totalCredit) < 0.01M;
        }

        private EntryDetailDto MapToDto(EntryDetail entity)
        {
            return new EntryDetailDto
            {
                Id = entity.Id,
                JournalId = entity.JournalId,
                JournalNumber = "",
                AccountId = entity.AccountId,
                AccountCode = "",
                AccountNameAR = "",
                DebitAmount = entity.DebitAmount,
                CreditAmount = entity.CreditAmount,
                Description = entity.Description,
                CostCenterId = entity.CostCenterId,
                CostCenterName = "",
                ProjectId = entity.ProjectId,
                ProjectName = "",
                CustomerId = entity.CustomerId,
                CustomerName = "",
                SupplierId = entity.SupplierId,
                SupplierName = "",
                TaxAmount = entity.TaxAmount,
                ReferenceNumber = entity.ReferenceNumber,
                CreatedAt = entity.CreatedAt,
                CreatedBy = entity.CreatedBy
            };
        }
    }
}