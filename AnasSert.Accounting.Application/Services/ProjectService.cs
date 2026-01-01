using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Services
{
    public interface IProjectService : IGenericService<Project, ProjectDto, CreateProjectDto, UpdateProjectDto>
    {
    }

    public class ProjectService(IAsyncRepository<Project> repository) : IProjectService
    {
        private readonly IAsyncRepository<Project> _repository = repository;

        // Explicit implementation for IGenericService.CreateAsync
        async Task<ProjectDto> IGenericService<Project, ProjectDto, CreateProjectDto, UpdateProjectDto>.CreateAsync(CreateProjectDto createDto, string createdBy)
        {
            return await CreateAsync(createDto, createdBy);
        }

        // Explicit implementation for IGenericService.UpdateAsync
        async Task IGenericService<Project, ProjectDto, CreateProjectDto, UpdateProjectDto>.UpdateAsync(int id, UpdateProjectDto updateDto, string modifiedBy)
        {
            await UpdateAsync(id, updateDto, modifiedBy);
        }

        public async Task<IReadOnlyList<ProjectDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            return entities.Select(MapToDto).ToList();
        }

        public async Task<ProjectDto?> GetByIdAsync(int id)
        {
            var e = await _repository.GetByIdAsync(id);
            if (e == null) return null;
            return MapToDto(e);
        }

        private ProjectDto MapToDto(Project e)
        {
            return new ProjectDto
            {
                Id = e.Id,
                ProjectCode = e.ProjectCode,
                ProjectName = e.ProjectName,
                ProjectDescription = e.ProjectDescription,
                ContractNumber = e.ContractNumber,
                ContractValue = e.ContractValue,
                ContractDate = e.ContractDate,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                ActualEndDate = e.ActualEndDate,
                Status = e.Status,
                TotalBudget = e.TotalBudget,
                ActualCost = e.ActualCost,
                CustomerId = e.CustomerId,
                CustomerName = e.Customer?.CustomerName ?? string.Empty,
                CompanyId = e.CompanyId
            };
        }

        public async Task<ProjectDto> CreateAsync(CreateProjectDto createDto, string createdBy)
        {
            var entity = new Project
            {
                ProjectCode = createDto.ProjectCode,
                ProjectName = createDto.ProjectName,
                ProjectDescription = createDto.ProjectDescription,
                ContractNumber = createDto.ContractNumber,
                ContractValue = createDto.ContractValue,
                ContractDate = createDto.ContractDate,
                StartDate = createDto.StartDate,
                EndDate = createDto.EndDate,
                TotalBudget = createDto.TotalBudget,
                CustomerId = createDto.CustomerId,
                CompanyId = createDto.CompanyId,
                Status = ProjectStatus.Pending,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(entity);
            return MapToDto(entity);
        }

        public async Task UpdateAsync(int id, UpdateProjectDto updateDto, string modifiedBy)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.ProjectCode = updateDto.ProjectCode;
                entity.ProjectName = updateDto.ProjectName;
                entity.ProjectDescription = updateDto.ProjectDescription;
                entity.ContractNumber = updateDto.ContractNumber;
                entity.ContractValue = updateDto.ContractValue;
                entity.ContractDate = updateDto.ContractDate;
                entity.StartDate = updateDto.StartDate;
                entity.EndDate = updateDto.EndDate;
                entity.ActualEndDate = updateDto.ActualEndDate;
                entity.TotalBudget = updateDto.TotalBudget;
                entity.Status = updateDto.Status;
                entity.CustomerId = updateDto.CustomerId;
                entity.CompanyId = updateDto.CompanyId;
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
