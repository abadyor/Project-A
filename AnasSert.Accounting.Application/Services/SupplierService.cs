using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Services
{
    public interface ISupplierService : IGenericService<Supplier, SupplierDto, CreateSupplierDto, UpdateSupplierDto>
    {
    }

    public class SupplierService(IAsyncRepository<Supplier> repository) : ISupplierService
    {
        private readonly IAsyncRepository<Supplier> _repository = repository;

        // Explicit implementation for IGenericService.CreateAsync
        async Task<SupplierDto> IGenericService<Supplier, SupplierDto, CreateSupplierDto, UpdateSupplierDto>.CreateAsync(CreateSupplierDto createDto, string createdBy)
        {
            return await CreateAsync(createDto, createdBy);
        }

        // Explicit implementation for IGenericService.UpdateAsync
        async Task IGenericService<Supplier, SupplierDto, CreateSupplierDto, UpdateSupplierDto>.UpdateAsync(int id, UpdateSupplierDto updateDto, string modifiedBy)
        {
            await UpdateAsync(id, updateDto, modifiedBy);
        }

        public async Task<IReadOnlyList<SupplierDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            return entities.Select(e => new SupplierDto
            {
                Id = e.Id,
                SupplierCode = e.SupplierCode,
                SupplierName = e.SupplierName,
                SupplierType = e.SupplierType,
                TaxNumber = e.TaxNumber,
                CompanyId = e.CompanyId,
                CurrentBalance = e.CurrentBalance,
                IsActive = e.IsActive
            }).ToList();
        }

        public async Task<SupplierDto?> GetByIdAsync(int id)
        {
            var e = await _repository.GetByIdAsync(id);
            if (e == null) return null;

            return new SupplierDto
            {
                Id = e.Id,
                SupplierCode = e.SupplierCode,
                SupplierName = e.SupplierName,
                SupplierType = e.SupplierType,
                TaxNumber = e.TaxNumber,
                CompanyId = e.CompanyId,
                CurrentBalance = e.CurrentBalance,
                IsActive = e.IsActive
            };
        }

        public async Task<SupplierDto> CreateAsync(CreateSupplierDto createDto, string createdBy)
        {
            var entity = new Supplier
            {
                SupplierCode = createDto.SupplierCode,
                SupplierName = createDto.SupplierName,
                SupplierType = createDto.SupplierType,
                TaxNumber = createDto.TaxNumber,
                CompanyId = createDto.CompanyId,
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);

            return new SupplierDto
            {
                Id = entity.Id,
                SupplierCode = entity.SupplierCode,
                SupplierName = entity.SupplierName
            };
        }

        public async Task UpdateAsync(int id, UpdateSupplierDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.SupplierCode = updateDto.SupplierCode;
                entity.SupplierName = updateDto.SupplierName;
                entity.SupplierType = updateDto.SupplierType;
                entity.TaxNumber = updateDto.TaxNumber;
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
    }
}
