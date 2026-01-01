using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GeneralJournalsController : BaseController<GeneralJournal, GeneralJournalDto, CreateGeneralJournalDto, UpdateGeneralJournalDto>
    {
        private readonly IGeneralJournalService _journalService;

        public GeneralJournalsController(IGeneralJournalService service) : base(service)
        {
            _journalService = service;
        }

        [HttpPost]
        public override async Task<ActionResult<GeneralJournalDto>> Create([FromBody] CreateGeneralJournalDto createDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            var result = await _journalService.CreateAsync(createDto, userId);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public override async Task<IActionResult> Update(int id, [FromBody] UpdateGeneralJournalDto updateDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _journalService.UpdateAsync(id, updateDto, userId);
            return NoContent();
        }

        [HttpPost("{id}/submit")]
        public async Task<IActionResult> Submit(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _journalService.SubmitAsync(id, userId);
            return NoContent();
        }

        [HttpPost("{id}/approve")]
        public async Task<IActionResult> Approve(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _journalService.ApproveAsync(id, userId);
            return NoContent();
        }

        [HttpPost("{id}/post")]
        public async Task<IActionResult> Post(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _journalService.PostAsync(id, userId);
            return NoContent();
        }

        [HttpPost("{id}/reject")]
        public async Task<IActionResult> Reject(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _journalService.RejectAsync(id, userId);
            return NoContent();
        }

        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _journalService.CancelAsync(id, userId);
            return NoContent();
        }

        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetDetails(int id)
        {
            var journal = await _journalService.GetByIdAsync(id);
            if (journal == null)
                return NotFound();

            return Ok(journal);
        }
    }
}
