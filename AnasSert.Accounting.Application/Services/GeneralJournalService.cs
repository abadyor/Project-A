using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Services
{
    public interface IGeneralJournalService : IGenericService<GeneralJournal, GeneralJournalDto, CreateGeneralJournalDto, UpdateGeneralJournalDto>
    {
        Task SubmitAsync(int id, string submittedBy);
        Task ApproveAsync(int id, string approvedBy);
        Task PostAsync(int id, string postedBy);
        Task RejectAsync(int id, string rejectedBy);
        Task CancelAsync(int id, string cancelledBy);
    }

    public class GeneralJournalService : IGeneralJournalService
    {
        private readonly IAsyncRepository<GeneralJournal> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public GeneralJournalService(
            IAsyncRepository<GeneralJournal> repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<GeneralJournalDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            return entities.Select(MapToDto).ToList();
        }

        public async Task<GeneralJournalDto?> GetByIdAsync(int id)
        {
            var e = await _repository.GetByIdAsync(id);
            if (e == null) return null;
            return MapToDto(e);
        }

        private GeneralJournalDto MapToDto(GeneralJournal e)
        {
            return new GeneralJournalDto
            {
                Id = e.Id,
                JournalNumber = e.JournalNumber,
                JournalDate = e.JournalDate,
                CompanyId = e.CompanyId,
                Description = e.Description,
                TotalDebit = e.TotalDebit,
                TotalCredit = e.TotalCredit,
                Type = e.Type,
                ReferenceNumber = e.ReferenceNumber,
                Status = e.Status,
                PostedBy = e.PostedBy,
                PostedDate = e.PostedDate,
                CreatedBy = e.CreatedBy,
                CreatedAt = e.CreatedAt, // Changed from CreatedDate to CreatedAt
                LastModifiedBy = e.LastModifiedBy,
                LastModifiedAt = e.LastModifiedAt, // Changed from LastModifiedAt to LastModifiedAt
                EntryDetails = e.EntryDetails.Select(d => new EntryDetailDto
                {
                    Id = d.Id,
                    AccountId = d.AccountId,
                    AccountName = d.Account?.AccountNameAR ?? string.Empty,
                    DebitAmount = d.DebitAmount,
                    CreditAmount = d.CreditAmount,
                    Description = d.Description,
                    ProjectId = d.ProjectId,
                    CostCenterId = d.CostCenterId
                }).ToList()
            };
        }


        public async Task<GeneralJournalDto> CreateAsync(CreateGeneralJournalDto createDto, string createdBy)
        {
            ValidateBalance(createDto.EntryDetails.Select(d => (d.DebitAmount, d.CreditAmount)));

            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var entity = new GeneralJournal
                {
                    JournalNumber = createDto.JournalNumber,
                    JournalDate = createDto.JournalDate,
                    CompanyId = createDto.CompanyId,
                    Description = createDto.Description,
                    Type = createDto.Type,
                    ReferenceNumber = createDto.ReferenceNumber,
                    Status = JournalStatus.Draft,
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.UtcNow, // Changed from CreatedDate to CreatedAt
                    TotalDebit = createDto.EntryDetails.Sum(d => d.DebitAmount),
                    TotalCredit = createDto.EntryDetails.Sum(d => d.CreditAmount),
                    EntryDetails = createDto.EntryDetails.Select(d => new EntryDetail
                    {
                        AccountId = d.AccountId,
                        DebitAmount = d.DebitAmount,
                        CreditAmount = d.CreditAmount,
                        Description = d.Description,
                        ProjectId = d.ProjectId,
                        CostCenterId = d.CostCenterId
                    }).ToList()
                };

                _repository.Add(entity);
                await _unitOfWork.SaveChangesAsync();
                return MapToDto(entity);
            });
        }

        public async Task UpdateAsync(int id, UpdateGeneralJournalDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return;

            if (entity.Status == JournalStatus.Posted || entity.Status == JournalStatus.Approved)
                throw new Exception("Cannot update a posted or approved journal entry.");

            ValidateBalance(updateDto.EntryDetails.Select(d => (d.DebitAmount, d.CreditAmount)));

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                entity.JournalDate = updateDto.JournalDate;
                entity.Description = updateDto.Description;
                entity.Type = updateDto.Type;
                entity.ReferenceNumber = updateDto.ReferenceNumber;
                entity.LastModifiedBy = modifiedBy;
                entity.LastModifiedAt = DateTime.UtcNow; // Changed from LastModifiedAt to LastModifiedAt
                entity.TotalDebit = updateDto.EntryDetails.Sum(d => d.DebitAmount);
                entity.TotalCredit = updateDto.EntryDetails.Sum(d => d.CreditAmount);

                // Simple line update logic: clear and re-add
                entity.EntryDetails.Clear();
                foreach (var d in updateDto.EntryDetails)
                {
                    entity.EntryDetails.Add(new EntryDetail
                    {
                        AccountId = d.AccountId,
                        DebitAmount = d.DebitAmount,
                        CreditAmount = d.CreditAmount,
                        Description = d.Description,
                        ProjectId = d.ProjectId,
                        CostCenterId = d.CostCenterId
                    });
                }

                _repository.Update(entity);
                await _unitOfWork.SaveChangesAsync();
            });
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                if (entity.Status == JournalStatus.Posted || entity.Status == JournalStatus.Approved)
                    throw new Exception("Cannot delete a posted or approved journal entry.");
                await _repository.DeleteAsync(entity);
            }
        }

        public async Task SubmitAsync(int id, string submittedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return;
            if (entity.Status != JournalStatus.Draft) return;

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                entity.Status = JournalStatus.Submitted;
                entity.SubmittedBy = submittedBy;
                entity.SubmittedDate = DateTime.UtcNow;
                _repository.Update(entity);
                await _unitOfWork.SaveChangesAsync();
            });
        }

        public async Task ApproveAsync(int id, string approvedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return;
            if (entity.Status != JournalStatus.Submitted) return;

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                entity.Status = JournalStatus.Approved;
                entity.ApprovedBy = approvedBy;
                entity.ApprovedDate = DateTime.UtcNow;
                _repository.Update(entity);
                await _unitOfWork.SaveChangesAsync();
            });
        }

        public async Task PostAsync(int id, string postedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return;
            if (entity.Status == JournalStatus.Posted) return;

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                entity.Status = JournalStatus.Posted;
                entity.PostedBy = postedBy;
                entity.PostedDate = DateTime.UtcNow;
                _repository.Update(entity);
                await _unitOfWork.SaveChangesAsync();
            });
        }

        public async Task RejectAsync(int id, string rejectedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return;
            if (entity.Status != JournalStatus.Submitted && entity.Status != JournalStatus.Approved) return;

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                entity.Status = JournalStatus.Rejected;
                entity.LastModifiedBy = rejectedBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                _repository.Update(entity);
                await _unitOfWork.SaveChangesAsync();
            });
        }

        public async Task CancelAsync(int id, string cancelledBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return;
            if (entity.Status == JournalStatus.Posted) return;

            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                entity.Status = JournalStatus.Cancelled;
                entity.LastModifiedBy = cancelledBy;
                entity.LastModifiedAt = DateTime.UtcNow;
                _repository.Update(entity);
                await _unitOfWork.SaveChangesAsync();
            });
        }

        private void ValidateBalance(IEnumerable<(decimal Debit, decimal Credit)> entries)
        {
            var totalDebit = entries.Sum(e => e.Debit);
            var totalCredit = entries.Sum(e => e.Credit);

            if (totalDebit != totalCredit)
            {
                throw new Exception($"Journal entry is not balanced. Total Debit: {totalDebit}, Total Credit: {totalCredit}");
            }
        }
    }
}
