using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentOrdersController : BaseController<PaymentOrder, PaymentOrderDto, CreatePaymentOrderDto, UpdatePaymentOrderDto>
    {
        private readonly IPaymentOrderService _paymentOrderService;

        public PaymentOrdersController(IPaymentOrderService service) : base(service)
        {
            _paymentOrderService = service;
        }

        [HttpPost]
        public override async Task<ActionResult<PaymentOrderDto>> Create([FromBody] CreatePaymentOrderDto createDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            var result = await _paymentOrderService.CreateAsync(createDto, userId);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public override async Task<IActionResult> Update(int id, [FromBody] UpdatePaymentOrderDto updateDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _paymentOrderService.UpdateAsync(id, updateDto, userId);
            return NoContent();
        }

        // عمليات سير العمل
        [HttpPost("{id}/submit")]
        public async Task<IActionResult> SubmitForApproval(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _paymentOrderService.SubmitForApprovalAsync(id, userId);
            return NoContent();
        }

        [HttpPost("{id}/approve")]
        public async Task<IActionResult> Approve(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _paymentOrderService.ApproveAsync(id, userId);
            return NoContent();
        }

        [HttpPost("{id}/reject")]
        public async Task<IActionResult> Reject(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _paymentOrderService.RejectAsync(id, userId);
            return NoContent();
        }

        [HttpPost("{id}/execute")]
        public async Task<IActionResult> ExecutePayment(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _paymentOrderService.ExecutePaymentAsync(id, userId);
            return NoContent();
        }

        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _paymentOrderService.CancelAsync(id, userId);
            return NoContent();
        }

        // عرض تفاصيل أمر الدفع
        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetDetails(int id)
        {
            var paymentOrder = await _paymentOrderService.GetByIdAsync(id);
            if (paymentOrder == null)
                return NotFound();

            return Ok(paymentOrder);
        }

        // عرض تاريخ الموافقات
        [HttpGet("{id}/approval-history")]
        public async Task<IActionResult> GetApprovalHistory(int id)
        {
            var history = await _paymentOrderService.GetApprovalHistoryAsync(id);
            return Ok(history);
        }

        // إنشاء قيد محاسبي لأمر الدفع
        [HttpPost("{id}/generate-journal")]
        public async Task<IActionResult> GenerateJournal(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            var journal = await _paymentOrderService.GenerateJournalAsync(id, userId);
            return CreatedAtAction("GetById", "GeneralJournals", new { id = journal.Id }, journal);
        }
    }
}