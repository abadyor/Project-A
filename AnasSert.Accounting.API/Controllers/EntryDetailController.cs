using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EntryDetailController : ControllerBase
    {
        private readonly EntryDetailService _service;

        public EntryDetailController(EntryDetailService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var entries = await _service.GetAllAsync();
            return Ok(entries);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var entry = await _service.GetByIdAsync(id);
            if (entry == null)
                return NotFound();
            return Ok(entry);
        }

        [HttpGet("journal/{journalId}")]
        public async Task<IActionResult> GetByJournal(int journalId)
        {
            var entries = await _service.GetByJournalIdAsync(journalId);
            return Ok(entries);
        }

        [HttpGet("account/{accountId}")]
        public async Task<IActionResult> GetByAccount(int accountId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var entries = await _service.GetByAccountIdAsync(accountId, startDate, endDate);
            return Ok(entries);
        }

        [HttpGet("account/{accountId}/balance")]
        public async Task<IActionResult> GetAccountBalance(int accountId, [FromQuery] DateTime asOfDate)
        {
            var balance = await _service.GetAccountBalanceAsync(accountId, asOfDate);
            return Ok(new { Balance = balance });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEntryDetailDto createDto)
        {
            try
            {
                var entry = await _service.CreateAsync(createDto, "System"); // Default user
                return Ok(entry);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPost("batch")]
        public async Task<IActionResult> CreateBatch(List<CreateEntryDetailDto> entries)
        {
            try
            {
                var createdEntries = await _service.CreateBatchAsync(entries);
                return Ok(createdEntries);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateEntryDetailDto updateDto)
        {
            try
            {
                await _service.UpdateAsync(id, updateDto, "System"); // Default user
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPut("batch")]
        public async Task<IActionResult> UpdateBatch(List<UpdateEntryDetailDto> entries)
        {
            try
            {
                await _service.UpdateBatchAsync(entries);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPost("validate/{journalId}")]
        public async Task<IActionResult> ValidateEntryDetails(int journalId)
        {
            var isValid = await _service.ValidateEntryDetailsAsync(journalId);
            return Ok(new { IsValid = isValid });
        }

        [HttpPost("validate-balance/{journalId}")]
        public async Task<IActionResult> CheckDebitCreditBalance(int journalId)
        {
            var isBalanced = await _service.CheckDebitCreditBalanceAsync(journalId);
            return Ok(new { IsBalanced = isBalanced });
        }
    }
}