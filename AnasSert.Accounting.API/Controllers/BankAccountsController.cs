using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BankAccountsController : BaseController<BankAccount, BankAccountDto, CreateBankAccountDto, UpdateBankAccountDto>
    {
        private readonly IBankService _bankService;

        public BankAccountsController(IBankService service) : base(service)
        {
            _bankService = service;
        }

        [HttpPost]
        public override async Task<ActionResult<BankAccountDto>> Create([FromBody] CreateBankAccountDto createDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            var result = await _bankService.CreateAsync(createDto, userId);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public override async Task<IActionResult> Update(int id, [FromBody] UpdateBankAccountDto updateDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _bankService.UpdateAsync(id, updateDto, userId);
            return NoContent();
        }

        // عمليات إدارة الحسابات البنكية
        [HttpPost("{id}/deposit")]
        public async Task<IActionResult> Deposit(int id, [FromBody] BankTransactionDto transactionDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _bankService.DepositAsync(id, transactionDto, userId);
            return NoContent();
        }

        [HttpPost("{id}/withdraw")]
        public async Task<IActionResult> Withdraw(int id, [FromBody] BankTransactionDto transactionDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _bankService.WithdrawAsync(id, transactionDto, userId);
            return NoContent();
        }

        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer([FromBody] BankTransferDto transferDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _bankService.TransferAsync(transferDto.FromAccountId, transferDto.ToAccountId, transferDto.Transaction, userId);
            return NoContent();
        }

        [HttpPost("{id}/reconcile-statement")]
        public async Task<IActionResult> ReconcileStatement(int id, [FromBody] BankStatementDto statementDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _bankService.ReconcileStatementAsync(id, statementDto, userId);
            return NoContent();
        }

        [HttpPost("{id}/close")]
        public async Task<IActionResult> Close(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _bankService.CloseAsync(id, userId);
            return NoContent();
        }

        [HttpPost("{id}/freeze")]
        public async Task<IActionResult> Freeze(int id, [FromBody] FreezeAccountDto freezeDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _bankService.FreezeAsync(id, userId, freezeDto.Reason);
            return NoContent();
        }

        [HttpPost("{id}/unfreeze")]
        public async Task<IActionResult> Unfreeze(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _bankService.UnfreezeAsync(id, userId);
            return NoContent();
        }

        [HttpPost("{id}/suspend")]
        public async Task<IActionResult> Suspend(int id, [FromBody] SuspendAccountDto suspendDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _bankService.SuspendAsync(id, userId, suspendDto.Reason);
            return NoContent();
        }

        [HttpPost("{id}/reactivate")]
        public async Task<IActionResult> Reactivate(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _bankService.ReactivateAsync(id, userId);
            return NoContent();
        }

        // عرض البيانات
        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetDetails(int id)
        {
            var account = await _bankService.GetByIdAsync(id);
            if (account == null)
                return NotFound();

            return Ok(account);
        }

        [HttpGet("{id}/statement-history")]
        public async Task<IActionResult> GetStatementHistory(int id)
        {
            var history = await _bankService.GetStatementHistoryAsync(id);
            return Ok(history);
        }

        [HttpGet("{id}/transaction-history")]
        public async Task<IActionResult> GetTransactionHistory(int id)
        {
            var history = await _bankService.GetTransactionHistoryAsync(id);
            return Ok(history);
        }

        // إنشاء القيود المحاسبية
        [HttpPost("transactions/{transactionId}/generate-deposit-journal")]
        public async Task<IActionResult> GenerateDepositJournal(int transactionId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            var journal = await _bankService.GenerateDepositJournalAsync(transactionId, userId);
            return CreatedAtAction("GetById", "GeneralJournals", new { id = journal.Id }, journal);
        }

        [HttpPost("transactions/{transactionId}/generate-withdrawal-journal")]
        public async Task<IActionResult> GenerateWithdrawalJournal(int transactionId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            var journal = await _bankService.GenerateWithdrawalJournalAsync(transactionId, userId);
            return CreatedAtAction("GetById", "GeneralJournals", new { id = journal.Id }, journal);
        }

        // Statement operations
        [HttpGet("statements/{id}")]
        public async Task<IActionResult> GetStatementById(int id)
        {
            var result = await _bankService.GetStatementByIdAsync(id);
            if (result == null)
                return NotFound();
            return Ok();
        }

        [HttpPost("statements")]
        public async Task<IActionResult> AddStatement([FromBody] CreateBankStatementDto statementDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            var result = await _bankService.AddStatementAsync(statementDto, userId);
            return CreatedAtAction(nameof(GetStatementById), new { id = result.Id }, result);
        }

        [HttpPut("statements/{id}")]
        public async Task<IActionResult> UpdateStatement(int id, [FromBody] UpdateBankStatementDto statementDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _bankService.UpdateStatementAsync(id, statementDto, userId);
            return NoContent();
        }

        [HttpDelete("statements/{id}")]
        public async Task<IActionResult> DeleteStatement(int id)
        {
            await _bankService.DeleteStatementAsync(id);
            return NoContent();
        }
    }

    // DTOs إضافية
    public class BankTransferDto
    {
        public int FromAccountId { get; set; }
        public int ToAccountId { get; set; }
        public BankTransactionDto Transaction { get; set; } = new();
    }

    public class FreezeAccountDto
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class SuspendAccountDto
    {
        public string Reason { get; set; } = string.Empty;
    }
}
