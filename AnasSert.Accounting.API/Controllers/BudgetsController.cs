using System.Collections.Generic;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BudgetsController : ControllerBase
    {
        private readonly IBudgetingService _budgetingService;

        public BudgetsController(IBudgetingService budgetingService)
        {
            _budgetingService = budgetingService;
        }

        [HttpPost("project-budgets")]
        public async Task<ActionResult<ProjectBudgetDto>> CreateBudget(CreateProjectBudgetDto budgetDto)
        {
            return Ok(await _budgetingService.CreateBudgetAsync(budgetDto));
        }

        [HttpGet("projects/{projectId}/budgets")]
        public async Task<ActionResult<IReadOnlyList<ProjectBudgetDto>>> GetProjectBudgets(int projectId)
        {
            return Ok(await _budgetingService.GetProjectBudgetsAsync(projectId));
        }

        [HttpGet("project-budgets/{id}")]
        public async Task<ActionResult<ProjectBudgetDto>> GetBudgetById(int id)
        {
            return Ok(await _budgetingService.GetBudgetByIdAsync(id));
        }

        [HttpPut("project-budgets/{id}")]
        public async Task<ActionResult> UpdateBudget(int id, UpdateProjectBudgetDto budgetDto)
        {
            await _budgetingService.UpdateBudgetAsync(id, budgetDto);
            return NoContent();
        }

        [HttpDelete("project-budgets/{id}")]
        public async Task<ActionResult> DeleteBudget(int id)
        {
            await _budgetingService.DeleteBudgetAsync(id);
            return NoContent();
        }

        // Allocations
        [HttpGet("allocations")]
        public async Task<ActionResult<IReadOnlyList<CostAllocationDto>>> GetAllAllocations()
        {
            return Ok(await _budgetingService.GetAllAllocationsAsync());
        }

        [HttpGet("allocations/{id}")]
        public async Task<ActionResult<CostAllocationDto>> GetAllocationById(int id)
        {
            return Ok(await _budgetingService.GetAllocationByIdAsync(id));
        }

        [HttpPost("allocations")]
        public async Task<ActionResult<CostAllocationDto>> CreateAllocation(CreateCostAllocationDto allocationDto)
        {
            return Ok(await _budgetingService.CreateAllocationAsync(allocationDto));
        }

        [HttpPut("allocations/{id}")]
        public async Task<ActionResult> UpdateAllocation(int id, UpdateCostAllocationDto allocationDto)
        {
            await _budgetingService.UpdateAllocationAsync(id, allocationDto);
            return NoContent();
        }

        [HttpDelete("allocations/{id}")]
        public async Task<ActionResult> DeleteAllocation(int id)
        {
            await _budgetingService.DeleteAllocationAsync(id);
            return NoContent();
        }

        // Provisions
        [HttpGet("provisions/project/{projectId}")]
        public async Task<ActionResult<IReadOnlyList<ProjectProvisionDto>>> GetProvisions(int projectId)
        {
            return Ok(await _budgetingService.GetProvisionsAsync(projectId));
        }

        [HttpGet("provisions/{id}")]
        public async Task<ActionResult<ProjectProvisionDto>> GetProvisionById(int id)
        {
            return Ok(await _budgetingService.GetProvisionByIdAsync(id));
        }

        [HttpPost("provisions")]
        public async Task<ActionResult<ProjectProvisionDto>> CreateProvision(CreateProjectProvisionDto provisionDto)
        {
            return Ok(await _budgetingService.CreateProvisionAsync(provisionDto));
        }

        [HttpPut("provisions/{id}")]
        public async Task<ActionResult> UpdateProvision(int id, UpdateProjectProvisionDto provisionDto)
        {
            await _budgetingService.UpdateProvisionAsync(id, provisionDto);
            return NoContent();
        }

        [HttpDelete("provisions/{id}")]
        public async Task<ActionResult> DeleteProvision(int id)
        {
            await _budgetingService.DeleteProvisionAsync(id);
            return NoContent();
        }
    }
}
