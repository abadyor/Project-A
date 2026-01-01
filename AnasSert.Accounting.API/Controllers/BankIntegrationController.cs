using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BankIntegrationController : BaseController<BankIntegration, BankIntegrationDto, CreateBankIntegrationDto, UpdateBankIntegrationDto>
    {
        private readonly IGenericService<BankIntegration, BankIntegrationDto, CreateBankIntegrationDto, UpdateBankIntegrationDto> _integrationService;

        public BankIntegrationController(
            IGenericService<BankIntegration, BankIntegrationDto, CreateBankIntegrationDto, UpdateBankIntegrationDto> integrationService)
            : base(integrationService)
        {
            _integrationService = integrationService;
        }

        [HttpPost("setup")]
        public async Task<ActionResult<BankIntegrationDto>> SetupIntegration(CreateBankIntegrationDto dto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
                var result = await _integrationService.CreateAsync(dto, userId);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{integrationId}/sync")]
        public async Task<ActionResult<SyncResultDto>> SyncBankData(int integrationId)
        {
            try
            {
                // This would typically trigger a bank sync process
                // For now, returning a mock result
                var result = new SyncResultDto
                {
                    IntegrationId = integrationId,
                    Success = true,
                    TransactionsImported = 25,
                    LastSyncDate = DateTime.UtcNow,
                    Message = "Bank data synchronized successfully"
                };

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new SyncResultDto
                {
                    IntegrationId = integrationId,
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [HttpPost("{integrationId}/test-connection")]
        public async Task<ActionResult<ConnectionTestResultDto>> TestConnection(int integrationId)
        {
            try
            {
                var integration = await _integrationService.GetByIdAsync(integrationId);
                if (integration == null)
                    return NotFound("Integration not found");

                // This would test the actual connection to bank API
                // For now, returning a mock result
                var result = new ConnectionTestResultDto
                {
                    IntegrationId = integrationId,
                    ConnectionSuccessful = true,
                    ResponseTime = 250, // milliseconds
                    Message = "Connection test successful"
                };

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new ConnectionTestResultDto
                {
                    IntegrationId = integrationId,
                    ConnectionSuccessful = false,
                    Message = ex.Message
                });
            }
        }

        [HttpPut("{integrationId}/activate")]
        public async Task<ActionResult<BankIntegrationDto>> ActivateIntegration(int integrationId)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";

                var updateDto = new UpdateBankIntegrationDto
                {
                    Status = IntegrationStatus.Active
                };

                await _integrationService.UpdateAsync(integrationId, updateDto, userId);
                return Ok();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{integrationId}/deactivate")]
        public async Task<ActionResult<BankIntegrationDto>> DeactivateIntegration(int integrationId)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";

                var updateDto = new UpdateBankIntegrationDto
                {
                    Status = IntegrationStatus.Inactive
                };

                await _integrationService.UpdateAsync(integrationId, updateDto, userId);
                return Ok();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("account/{bankAccountId}")]
        public async Task<ActionResult<IReadOnlyList<BankIntegrationDto>>> GetIntegrationsByAccount(int bankAccountId)
        {
            try
            {
                var integrations = await _integrationService.GetAllAsync();
                var accountIntegrations = integrations.Where(i => i.BankAccountId == bankAccountId).ToList();
                return Ok(accountIntegrations);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("active")]
        public async Task<ActionResult<IReadOnlyList<BankIntegrationDto>>> GetActiveIntegrations()
        {
            try
            {
                var integrations = await _integrationService.GetAllAsync();
                var activeIntegrations = integrations.Where(i => i.IsActive).ToList();
                return Ok(activeIntegrations);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("due-sync")]
        public async Task<ActionResult<IReadOnlyList<BankIntegrationDto>>> GetIntegrationsDueForSync()
        {
            try
            {
                var integrations = await _integrationService.GetAllAsync();
                var dueSync = integrations.Where(i => i.NeedsSync).ToList();
                return Ok(dueSync);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
