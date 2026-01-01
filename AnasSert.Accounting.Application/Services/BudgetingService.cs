using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Services
{
    public interface IBudgetingService
    {
        Task<ProjectBudgetDto> CreateBudgetAsync(CreateProjectBudgetDto budgetDto);
        Task<IReadOnlyList<ProjectBudgetDto>> GetProjectBudgetsAsync(int projectId);
        Task<ProjectBudgetDto> GetBudgetByIdAsync(int id);
        Task UpdateBudgetAsync(int id, UpdateProjectBudgetDto budgetDto);
        Task DeleteBudgetAsync(int id);

        Task<IReadOnlyList<CostAllocationDto>> GetAllAllocationsAsync();
        Task<CostAllocationDto> CreateAllocationAsync(CreateCostAllocationDto allocationDto);
        Task<CostAllocationDto> GetAllocationByIdAsync(int id);
        Task UpdateAllocationAsync(int id, UpdateCostAllocationDto allocationDto);
        Task DeleteAllocationAsync(int id);

        Task<IReadOnlyList<ProjectProvisionDto>> GetProvisionsAsync(int projectId);
        Task<ProjectProvisionDto> GetProvisionByIdAsync(int id);
        Task<ProjectProvisionDto> CreateProvisionAsync(CreateProjectProvisionDto provisionDto);
        Task UpdateProvisionAsync(int id, UpdateProjectProvisionDto provisionDto);
        Task DeleteProvisionAsync(int id);
    }

    public class BudgetingService : IBudgetingService
    {
        private readonly IAsyncRepository<ProjectBudget> _budgetRepository;
        private readonly IAsyncRepository<CostAllocation> _allocationRepository;
        private readonly IAsyncRepository<ProjectProvision> _provisionRepository;

        public BudgetingService(
            IAsyncRepository<ProjectBudget> budgetRepository,
            IAsyncRepository<CostAllocation> allocationRepository,
            IAsyncRepository<ProjectProvision> provisionRepository)
        {
            _budgetRepository = budgetRepository;
            _allocationRepository = allocationRepository;
            _provisionRepository = provisionRepository;
        }

        // Project Budget CRUD
        public async Task<IReadOnlyList<ProjectBudgetDto>> GetProjectBudgetsAsync(int projectId)
        {
            var entities = await _budgetRepository.ListAllAsync();
            return entities.Where(e => e.ProjectId == projectId).Select(MapToBudgetDto).ToList();
        }

        public async Task<ProjectBudgetDto> GetBudgetByIdAsync(int id)
        {
            var entity = await _budgetRepository.GetByIdAsync(id);
            return entity == null ? null! : MapToBudgetDto(entity);
        }

        public async Task<ProjectBudgetDto> CreateBudgetAsync(CreateProjectBudgetDto budgetDto)
        {
            var entity = new ProjectBudget
            {
                ProjectId = budgetDto.ProjectId,
                BudgetType = budgetDto.BudgetType,
                BudgetYear = budgetDto.BudgetYear,
                BudgetMonth = budgetDto.BudgetMonth,
                AccountId = budgetDto.AccountId,
                BudgetAmount = budgetDto.BudgetAmount,
                ActualAmount = 0,
                Variance = budgetDto.BudgetAmount
            };

            await _budgetRepository.AddAsync(entity);
            return MapToBudgetDto(entity);
        }

        public async Task UpdateBudgetAsync(int id, UpdateProjectBudgetDto budgetDto)
        {
            var entity = await _budgetRepository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.ProjectId = budgetDto.ProjectId;
                entity.BudgetType = budgetDto.BudgetType;
                entity.BudgetYear = budgetDto.BudgetYear;
                entity.BudgetMonth = budgetDto.BudgetMonth;
                entity.AccountId = budgetDto.AccountId;
                entity.BudgetAmount = budgetDto.BudgetAmount;
                // ActualAmount managed by system logic ideally, but allowed update here
                entity.Variance = entity.BudgetAmount - entity.ActualAmount;

                await _budgetRepository.UpdateAsync(entity);
            }
        }

        public async Task DeleteBudgetAsync(int id)
        {
            var entity = await _budgetRepository.GetByIdAsync(id);
            if (entity != null)
            {
                await _budgetRepository.DeleteAsync(entity);
            }
        }

        // Cost Allocation CRUD
        public async Task<IReadOnlyList<CostAllocationDto>> GetAllAllocationsAsync()
        {
            var entities = await _allocationRepository.ListAllAsync();
            return entities.Select(MapToAllocationDto).ToList();
        }

        public async Task<CostAllocationDto> GetAllocationByIdAsync(int id)
        {
            var entity = await _allocationRepository.GetByIdAsync(id);
            return entity == null ? null! : MapToAllocationDto(entity);
        }

        public async Task<CostAllocationDto> CreateAllocationAsync(CreateCostAllocationDto allocationDto)
        {
            var entity = new CostAllocation
            {
                AllocationCode = allocationDto.AllocationCode,
                AllocationName = allocationDto.AllocationName,
                SourceCompanyId = allocationDto.SourceCompanyId,
                AllocationType = allocationDto.AllocationType,
                AllocationMethod = allocationDto.AllocationMethod,
                TotalAmount = allocationDto.TotalAmount,
                StartDate = allocationDto.StartDate,
                EndDate = allocationDto.EndDate,
                AllocationStatus = AllocationStatus.Active
            };

            await _allocationRepository.AddAsync(entity);
            return MapToAllocationDto(entity);
        }

        public async Task UpdateAllocationAsync(int id, UpdateCostAllocationDto allocationDto)
        {
            var entity = await _allocationRepository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.AllocationCode = allocationDto.AllocationCode;
                entity.AllocationName = allocationDto.AllocationName;
                entity.SourceCompanyId = allocationDto.SourceCompanyId;
                entity.AllocationType = allocationDto.AllocationType;
                entity.AllocationMethod = allocationDto.AllocationMethod;
                entity.TotalAmount = allocationDto.TotalAmount;
                entity.StartDate = allocationDto.StartDate;
                entity.EndDate = allocationDto.EndDate;
                entity.AllocationStatus = allocationDto.AllocationStatus;

                await _allocationRepository.UpdateAsync(entity);
            }
        }

        public async Task DeleteAllocationAsync(int id)
        {
            var entity = await _allocationRepository.GetByIdAsync(id);
            if (entity != null)
            {
                await _allocationRepository.DeleteAsync(entity);
            }
        }

        // Project Provision CRUD
        public async Task<IReadOnlyList<ProjectProvisionDto>> GetProvisionsAsync(int projectId)
        {
            var entities = await _provisionRepository.ListAllAsync();
            return entities.Where(e => e.ProjectId == projectId).Select(MapToProvisionDto).ToList();
        }

        public async Task<ProjectProvisionDto> GetProvisionByIdAsync(int id)
        {
            var entity = await _provisionRepository.GetByIdAsync(id);
            return entity == null ? null! : MapToProvisionDto(entity);
        }

        public async Task<ProjectProvisionDto> CreateProvisionAsync(CreateProjectProvisionDto provisionDto)
        {
            var entity = new ProjectProvision
            {
                ProjectId = provisionDto.ProjectId,
                ProvisionType = provisionDto.ProvisionType,
                ProvisionAmount = provisionDto.ProvisionAmount,
                ProvisionDate = provisionDto.ProvisionDate,
                ExpectedUtilization = provisionDto.ExpectedUtilization,
                ActualUtilization = 0,
                Description = provisionDto.Description
            };

            await _provisionRepository.AddAsync(entity);
            return MapToProvisionDto(entity);
        }

        public async Task UpdateProvisionAsync(int id, UpdateProjectProvisionDto provisionDto)
        {
            var entity = await _provisionRepository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.ProjectId = provisionDto.ProjectId;
                entity.ProvisionType = provisionDto.ProvisionType;
                entity.ProvisionAmount = provisionDto.ProvisionAmount;
                entity.ProvisionDate = provisionDto.ProvisionDate;
                entity.ExpectedUtilization = provisionDto.ExpectedUtilization;
                entity.ActualUtilization = provisionDto.ActualUtilization;
                entity.Description = provisionDto.Description;

                await _provisionRepository.UpdateAsync(entity);
            }
        }

        public async Task DeleteProvisionAsync(int id)
        {
            var entity = await _provisionRepository.GetByIdAsync(id);
            if (entity != null)
            {
                await _provisionRepository.DeleteAsync(entity);
            }
        }

        private ProjectBudgetDto MapToBudgetDto(ProjectBudget e)
        {
            return new ProjectBudgetDto
            {
                Id = e.Id,
                ProjectId = e.ProjectId,
                BudgetType = e.BudgetType,
                BudgetYear = e.BudgetYear,
                BudgetMonth = e.BudgetMonth,
                AccountId = e.AccountId,
                BudgetAmount = e.BudgetAmount,
                ActualAmount = e.ActualAmount,
                Variance = e.Variance
            };
        }

        private CostAllocationDto MapToAllocationDto(CostAllocation e)
        {
            return new CostAllocationDto
            {
                Id = e.Id,
                AllocationCode = e.AllocationCode,
                AllocationName = e.AllocationName,
                SourceCompanyId = e.SourceCompanyId,
                AllocationType = e.AllocationType,
                AllocationMethod = e.AllocationMethod,
                TotalAmount = e.TotalAmount,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                AllocationStatus = e.AllocationStatus
            };
        }

        private ProjectProvisionDto MapToProvisionDto(ProjectProvision e)
        {
            return new ProjectProvisionDto
            {
                Id = e.Id,
                ProjectId = e.ProjectId,
                ProvisionType = e.ProvisionType,
                ProvisionAmount = e.ProvisionAmount,
                ProvisionDate = e.ProvisionDate,
                ExpectedUtilization = e.ExpectedUtilization,
                ActualUtilization = e.ActualUtilization,
                Description = e.Description
            };
        }
    }
}
