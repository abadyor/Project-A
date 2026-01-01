using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SupplierInvoicesController : BaseController<SupplierInvoice, SupplierInvoiceDto, CreateSupplierInvoiceDto, UpdateSupplierInvoiceDto>
    {
        private readonly ISupplierInvoiceService _invoiceService;

        public SupplierInvoicesController(ISupplierInvoiceService service) : base(service)
        {
            _invoiceService = service;
        }

        [HttpPost]
        public override async Task<ActionResult<SupplierInvoiceDto>> Create([FromBody] CreateSupplierInvoiceDto createDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            var result = await _invoiceService.CreateAsync(createDto, userId);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public override async Task<IActionResult> Update(int id, [FromBody] UpdateSupplierInvoiceDto updateDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _invoiceService.UpdateAsync(id, updateDto, userId);
            return NoContent();
        }

        // عمليات حالة الفاتورة
        [HttpPost("{id}/receive")]
        public async Task<IActionResult> Receive(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _invoiceService.ReceiveAsync(id, userId);
            return NoContent();
        }

        [HttpPost("{id}/record-payment")]
        public async Task<IActionResult> RecordPayment(int id, [FromBody] PaymentRecordDto paymentDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _invoiceService.RecordPaymentAsync(id, paymentDto, userId);
            return NoContent();
        }

        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _invoiceService.CancelAsync(id, userId);
            return NoContent();
        }

        [HttpPost("{id}/mark-overdue")]
        public async Task<IActionResult> MarkOverdue(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _invoiceService.MarkOverdueAsync(id, userId);
            return NoContent();
        }

        // عرض تفاصيل الفاتورة
        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetDetails(int id)
        {
            var invoice = await _invoiceService.GetByIdAsync(id);
            if (invoice == null)
                return NotFound();

            return Ok(invoice);
        }

        // عرض تاريخ المدفوعات للفاتورة
        [HttpGet("{id}/payment-history")]
        public async Task<IActionResult> GetPaymentHistory(int id)
        {
            var payments = await _invoiceService.GetPaymentHistoryAsync(id);
            return Ok(payments);
        }

        // إنشاء قيد محاسبي للفاتورة
        [HttpPost("{id}/generate-journal")]
        public async Task<IActionResult> GenerateJournal(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            var journal = await _invoiceService.GenerateJournalAsync(id, userId);
            return CreatedAtAction("GetById", "GeneralJournals", new { id = journal.Id }, journal);
        }
    }
}
