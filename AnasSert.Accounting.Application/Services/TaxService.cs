using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Services
{
    public interface ITaxService : IGenericService<TaxRate, TaxRateDto, CreateTaxRateDto, UpdateTaxRateDto>
    {
        Task<IReadOnlyList<TaxRateDto>> GetByCompanyIdAsync(int companyId);
    }

    public class TaxService(IAsyncRepository<TaxRate> repository) : ITaxService
    {
        private readonly IAsyncRepository<TaxRate> _repository = repository;

        // Explicit implementation for IGenericService.CreateAsync
        async Task<TaxRateDto> IGenericService<TaxRate, TaxRateDto, CreateTaxRateDto, UpdateTaxRateDto>.CreateAsync(CreateTaxRateDto createDto, string createdBy)
        {
            return await CreateAsync(createDto, createdBy);
        }

        // Explicit implementation for IGenericService.UpdateAsync
        async Task IGenericService<TaxRate, TaxRateDto, CreateTaxRateDto, UpdateTaxRateDto>.UpdateAsync(int id, UpdateTaxRateDto updateDto, string modifiedBy)
        {
            await UpdateAsync(id, updateDto, modifiedBy);
        }

        public async Task<IReadOnlyList<TaxRateDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            return entities.Select(MapToDto).ToList();
        }

        public async Task<IReadOnlyList<TaxRateDto>> GetByCompanyIdAsync(int companyId)
        {
            var entities = await _repository.ListAllAsync();
            return entities.Where(e => e.CompanyId == companyId).Select(MapToDto).ToList();
        }

        public async Task<TaxRateDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : MapToDto(entity);
        }

        public async Task<TaxRateDto> CreateAsync(CreateTaxRateDto createDto, string createdBy)
        {
            var entity = new TaxRate
            {
                TaxCode = createDto.TaxCode,
                TaxNameAR = createDto.TaxNameAR,
                TaxNameEN = createDto.TaxNameEN,
                TaxRateValue = createDto.TaxRateValue,
                TaxType = (TaxType)createDto.TaxType,
                EffectiveDate = createDto.EffectiveDate,
                CompanyId = createDto.CompanyId,
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);
            return MapToDto(entity);
        }

        public async Task UpdateAsync(int id, UpdateTaxRateDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.TaxCode = updateDto.TaxCode;
                entity.TaxNameAR = updateDto.TaxNameAR;
                entity.TaxNameEN = updateDto.TaxNameEN;
                entity.TaxRateValue = updateDto.TaxRateValue;
                entity.TaxType = (TaxType)updateDto.TaxType;
                entity.EffectiveDate = updateDto.EffectiveDate;
                entity.CompanyId = updateDto.CompanyId;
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

        private TaxRateDto MapToDto(TaxRate e)
        {
            return new TaxRateDto
            {
                Id = e.Id,
                TaxCode = e.TaxCode,
                TaxNameAR = e.TaxNameAR,
                TaxNameEN = e.TaxNameEN,
                TaxRateValue = e.TaxRateValue,
                TaxType = (int)e.TaxType,
                EffectiveDate = e.EffectiveDate,
                IsActive = e.IsActive,
                CompanyId = e.CompanyId
            };
        }
    }
}
