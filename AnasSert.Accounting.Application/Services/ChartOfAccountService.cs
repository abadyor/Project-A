using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Services
{
    public interface IChartOfAccountService : IGenericService<ChartOfAccount, ChartOfAccountDto, CreateChartOfAccountDto, UpdateChartOfAccountDto>
    {
    }

    public class ChartOfAccountService : IChartOfAccountService
    {
        private readonly IAsyncRepository<ChartOfAccount> _repository;

        public ChartOfAccountService(IAsyncRepository<ChartOfAccount> repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<ChartOfAccountDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            return entities.Select(e => new ChartOfAccountDto
            {
                Id = e.Id,
                AccountCode = e.AccountCode,
                AccountNameAR = e.AccountNameAR,
                AccountNameEN = e.AccountNameEN,
                Type = e.Type,
                AccountNature = e.AccountNature,
                ParentAccountId = e.ParentAccountId,
                CompanyId = e.CompanyId,
                Level = e.Level,
                IsActive = e.IsActive,
                Taxable = e.Taxable
            }).ToList();
        }

        public async Task<ChartOfAccountDto?> GetByIdAsync(int id)
        {
            var e = await _repository.GetByIdAsync(id);
            if (e == null) return null;

            return new ChartOfAccountDto
            {
                Id = e.Id,
                AccountCode = e.AccountCode,
                AccountNameAR = e.AccountNameAR,
                AccountNameEN = e.AccountNameEN,
                Type = e.Type,
                AccountNature = e.AccountNature,
                ParentAccountId = e.ParentAccountId,
                CompanyId = e.CompanyId,
                Level = e.Level,
                IsActive = e.IsActive,
                Taxable = e.Taxable
            };
        }

        public async Task<ChartOfAccountDto> CreateAsync(CreateChartOfAccountDto createDto, string createdBy)
        {
            var entity = new ChartOfAccount
            {
                AccountCode = createDto.AccountCode,
                AccountNameAR = createDto.AccountNameAR,
                AccountNameEN = createDto.AccountNameEN,
                Type = createDto.Type,
                AccountNature = createDto.AccountNature,
                ParentAccountId = createDto.ParentAccountId,
                CompanyId = createDto.CompanyId,
                Taxable = createDto.Taxable,
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);

            return new ChartOfAccountDto
            {
                Id = entity.Id,
                AccountCode = entity.AccountCode,
                AccountNameAR = entity.AccountNameAR
            };
        }

        public async Task UpdateAsync(int id, UpdateChartOfAccountDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.AccountCode = updateDto.AccountCode;
                entity.AccountNameAR = updateDto.AccountNameAR;
                entity.AccountNameEN = updateDto.AccountNameEN;
                entity.Type = updateDto.Type;
                entity.AccountNature = updateDto.AccountNature;
                entity.ParentAccountId = updateDto.ParentAccountId;
                entity.CompanyId = updateDto.CompanyId;
                entity.Taxable = updateDto.Taxable;
                entity.IsActive = updateDto.IsActive;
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
    }
}
