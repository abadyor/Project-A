using System.Threading.Tasks;
using System.Security.Claims;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentOrderService _orderService;
        private readonly IIntercompanyInvoiceService _invoiceService;

        public PaymentsController(
            IPaymentOrderService orderService,
            IIntercompanyInvoiceService invoiceService)
        {
            _orderService = orderService;
            _invoiceService = invoiceService;
        }

        // Intercompany Invoices
        [HttpGet("intercompany-invoices")]
        public async Task<ActionResult<IReadOnlyList<IntercompanyInvoiceDto>>> GetAllInvoices()
        {
            return Ok(await _invoiceService.GetAllAsync());
        }

        [HttpGet("intercompany-invoices/{id}")]
        public async Task<ActionResult<IntercompanyInvoiceDto>> GetInvoiceById(int id)
        {
            return Ok(await _invoiceService.GetByIdAsync(id));
        }

        [HttpPost("intercompany-invoices")]
        public async Task<ActionResult<IntercompanyInvoiceDto>> CreateIntercompanyInvoice(CreateIntercompanyInvoiceDto invoiceDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            return Ok(await _invoiceService.CreateAsync(invoiceDto, userId));
        }

        [HttpPut("intercompany-invoices/{id}")]
        public async Task<ActionResult> UpdateInvoice(int id, UpdateIntercompanyInvoiceDto invoiceDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _invoiceService.UpdateAsync(id, invoiceDto, userId);
            return NoContent();
        }

        [HttpDelete("intercompany-invoices/{id}")]
        public async Task<ActionResult> DeleteInvoice(int id)
        {
            await _invoiceService.DeleteAsync(id);
            return NoContent();
        }

        // Payment Orders
        [HttpGet("orders")]
        public async Task<ActionResult<IReadOnlyList<PaymentOrderDto>>> GetAllOrders()
        {
            return Ok(await _orderService.GetAllAsync());
        }

        [HttpGet("orders/{id}")]
        public async Task<ActionResult<PaymentOrderDto>> GetOrderById(int id)
        {
            return Ok(await _orderService.GetByIdAsync(id));
        }

        [HttpPost("orders")]
        public async Task<ActionResult<PaymentOrderDto>> CreateOrder(CreatePaymentOrderDto orderDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            return Ok(await _orderService.CreateAsync(orderDto, userId));
        }

        [HttpPut("orders/{id}")]
        public async Task<ActionResult> UpdateOrder(int id, UpdatePaymentOrderDto orderDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
            await _orderService.UpdateAsync(id, orderDto, userId);
            return NoContent();
        }

        [HttpDelete("orders/{id}")]
        public async Task<ActionResult> DeleteOrder(int id)
        {
            await _orderService.DeleteAsync(id);
            return NoContent();
        }

        // TODO: Implement approval functionality
        // [HttpPost("orders/{id}/approve")]
        // public async Task<ActionResult<ApprovalChainDto>> ApproveOrder(int id, [FromQuery] int approverId, [FromQuery] string comments)
        // {
        //     return Ok(await _orderService.ApproveOrderAsync(id, approverId, comments));
        // }
    }
}
