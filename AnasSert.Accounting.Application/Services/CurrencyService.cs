using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Services
{
    public interface ICurrencyService : IGenericService<Currency, CurrencyDto, CreateCurrencyDto, UpdateCurrencyDto>
    {
    }

    public class CurrencyService(IAsyncRepository<Currency> repository) : ICurrencyService
    {
        private readonly IAsyncRepository<Currency> _repository = repository;

        // Explicit implementation for IGenericService.CreateAsync
        async Task<CurrencyDto> IGenericService<Currency, CurrencyDto, CreateCurrencyDto, UpdateCurrencyDto>.CreateAsync(CreateCurrencyDto createDto, string createdBy)
        {
            return await CreateAsync(createDto, createdBy);
        }

        // Explicit implementation for IGenericService.UpdateAsync
        async Task IGenericService<Currency, CurrencyDto, CreateCurrencyDto, UpdateCurrencyDto>.UpdateAsync(int id, UpdateCurrencyDto updateDto, string modifiedBy)
        {
            await UpdateAsync(id, updateDto, modifiedBy);
        }

        public async Task<IReadOnlyList<CurrencyDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            return entities.Select(e => new CurrencyDto
            {
                Id = e.Id,
                CurrencyCode = e.CurrencyCode,
                CurrencyName = e.CurrencyName,
                CurrencySymbol = e.CurrencySymbol,
                ExchangeRate = e.ExchangeRate,
                IsActive = e.IsActive,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.LastModifiedAt
            }).ToList();
        }

        public async Task<CurrencyDto?> GetByIdAsync(int id)
        {
            var e = await _repository.GetByIdAsync(id);
            if (e == null) return null;

            return new CurrencyDto
            {
                Id = e.Id,
                CurrencyCode = e.CurrencyCode,
                CurrencyName = e.CurrencyName,
                CurrencySymbol = e.CurrencySymbol,
                ExchangeRate = e.ExchangeRate,
                IsActive = e.IsActive,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.LastModifiedAt
            };
        }

        public async Task<CurrencyDto> CreateAsync(CreateCurrencyDto createDto, string createdBy)
        {
            var entity = new Currency
            {
                CurrencyCode = createDto.CurrencyCode,
                CurrencyName = createDto.CurrencyName,
                CurrencySymbol = createDto.CurrencySymbol,
                ExchangeRate = createDto.ExchangeRate,
                IsActive = createDto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);

            return new CurrencyDto
            {
                Id = entity.Id,
                CurrencyCode = entity.CurrencyCode,
                CurrencyName = entity.CurrencyName,
                CurrencySymbol = entity.CurrencySymbol,
                ExchangeRate = entity.ExchangeRate,
                IsActive = entity.IsActive,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.LastModifiedAt
            };
        }

        public async Task UpdateAsync(int id, UpdateCurrencyDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.CurrencyCode = updateDto.CurrencyCode;
                entity.CurrencyName = updateDto.CurrencyName;
                entity.CurrencySymbol = updateDto.CurrencySymbol;
                entity.ExchangeRate = updateDto.ExchangeRate;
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
