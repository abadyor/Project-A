using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Services
{
    public interface ICostCenterService : IGenericService<CostCenter, CostCenterDto, CreateCostCenterDto, UpdateCostCenterDto>
    {
    }

    public class CostCenterService : ICostCenterService
    {
        private readonly IAsyncRepository<CostCenter> _repository;

        public CostCenterService(IAsyncRepository<CostCenter> repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<CostCenterDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            return entities.Select(e => new CostCenterDto
            {
                Id = e.Id,
                CostCenterCode = e.CostCenterCode,
                CostCenterName = e.CostCenterName,
                Type = e.Type,
                ParentCostCenterId = e.ParentCostCenterId,
                ManagerId = e.ManagerId,
                CompanyId = e.CompanyId,
                Budget = e.Budget,
                IsActive = e.IsActive
            }).ToList();
        }

        public async Task<CostCenterDto?> GetByIdAsync(int id)
        {
            var e = await _repository.GetByIdAsync(id);
            if (e == null) return null;

            return new CostCenterDto
            {
                Id = e.Id,
                CostCenterCode = e.CostCenterCode,
                CostCenterName = e.CostCenterName,
                Type = e.Type,
                ParentCostCenterId = e.ParentCostCenterId,
                ManagerId = e.ManagerId,
                CompanyId = e.CompanyId,
                Budget = e.Budget,
                IsActive = e.IsActive
            };
        }

        public async Task<CostCenterDto> CreateAsync(CreateCostCenterDto createDto, string createdBy)
        {
            var entity = new CostCenter
            {
                CostCenterCode = createDto.CostCenterCode,
                CostCenterName = createDto.CostCenterName,
                Type = createDto.Type,
                ParentCostCenterId = createDto.ParentCostCenterId,
                ManagerId = createDto.ManagerId,
                CompanyId = createDto.CompanyId,
                Budget = createDto.Budget,
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);
            return new CostCenterDto
            {
                Id = entity.Id,
                CostCenterCode = entity.CostCenterCode,
                CostCenterName = entity.CostCenterName
            };
        }

        public async Task UpdateAsync(int id, UpdateCostCenterDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.CostCenterCode = updateDto.CostCenterCode;
                entity.CostCenterName = updateDto.CostCenterName;
                entity.Type = updateDto.Type;
                entity.ParentCostCenterId = updateDto.ParentCostCenterId;
                entity.ManagerId = updateDto.ManagerId;
                entity.CompanyId = updateDto.CompanyId;
                entity.Budget = updateDto.Budget;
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
