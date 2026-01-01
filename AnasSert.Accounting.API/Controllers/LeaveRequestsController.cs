using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/HR/leave-requests")]
    [Authorize]
    public class LeaveRequestsController : BaseController<LeaveRequest, LeaveRequestDto, CreateLeaveRequestDto, UpdateLeaveRequestDto>
    {
        private readonly IGenericService<LeaveRequest, LeaveRequestDto, CreateLeaveRequestDto, UpdateLeaveRequestDto> _leaveService;

        public LeaveRequestsController(
            IGenericService<LeaveRequest, LeaveRequestDto, CreateLeaveRequestDto, UpdateLeaveRequestDto> leaveService)
            : base(leaveService)
        {
            _leaveService = leaveService;
        }

        [HttpPost("submit")]
        public async Task<ActionResult<LeaveRequestDto>> SubmitLeaveRequest(CreateLeaveRequestDto dto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";
                var result = await _leaveService.CreateAsync(dto, userId);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("approve/{id}")]
        public async Task<ActionResult<LeaveRequestDto>> ApproveLeaveRequest(int id, [FromBody] ApproveLeaveRequestDto dto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";

                var updateDto = new UpdateLeaveRequestDto
                {
                    Status = LeaveStatus.Approved,
                    ApproverComments = dto.Comments
                };

                await _leaveService.UpdateAsync(id, updateDto, userId);
                return Ok();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("reject/{id}")]
        public async Task<ActionResult<LeaveRequestDto>> RejectLeaveRequest(int id, [FromBody] RejectLeaveRequestDto dto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.Identity?.Name ?? "System";

                var updateDto = new UpdateLeaveRequestDto
                {
                    Status = LeaveStatus.Rejected,
                    ApproverComments = dto.Comments
                };

                await _leaveService.UpdateAsync(id, updateDto, userId);
                return Ok();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult<IReadOnlyList<LeaveRequestDto>>> GetEmployeeLeaveRequests(int employeeId)
        {
            try
            {
                var leaveRequests = await _leaveService.GetAllAsync();
                var employeeRequests = leaveRequests.Where(lr => lr.EmployeeId == employeeId).ToList();
                return Ok(employeeRequests);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("pending")]
        public async Task<ActionResult<IReadOnlyList<LeaveRequestDto>>> GetPendingLeaveRequests()
        {
            try
            {
                var leaveRequests = await _leaveService.GetAllAsync();
                var pendingRequests = leaveRequests.Where(lr => lr.IsPending).ToList();
                return Ok(pendingRequests);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("balance/{employeeId}")]
        public async Task<ActionResult<IReadOnlyList<LeaveBalanceDto>>> GetLeaveBalance(int employeeId)
        {
            try
            {
                // This would typically be handled by a separate service
                // For now, returning empty list - implement in service layer
                return Ok(new List<LeaveBalanceDto>());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
