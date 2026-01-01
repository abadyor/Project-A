using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IAuthenticationService _authService;

        public UsersController(IAuthenticationService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<UserDto>>> GetAllUsers()
        {
            // Note: This would need to be implemented in AuthenticationService
            // For now, returning empty list
            return Ok(new List<UserDto>());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUserById(int id)
        {
            // Note: This would need to be implemented in AuthenticationService
            return NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<UserDto>> CreateUser(CreateUserDto request)
        {
            try
            {
                // Use register method for now
                var registerRequest = new RegisterRequestDto
                {
                    Username = request.Username,
                    Email = request.Email,
                    Password = request.Password,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    PhoneNumber = request.PhoneNumber
                };
                var result = await _authService.RegisterAsync(registerRequest);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateUser(int id, UpdateUserDto request)
        {
            // Note: This would need to be implemented in AuthenticationService
            return BadRequest(new { message = "Not implemented yet" });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            // Note: This would need to be implemented in AuthenticationService
            return BadRequest(new { message = "Not implemented yet" });
        }

        [HttpPost("{id}/assign-roles")]
        public async Task<ActionResult> AssignRoles(int id, [FromBody] List<int> roleIds)
        {
            // Note: This would need to be implemented in AuthenticationService
            return BadRequest(new { message = "Not implemented yet" });
        }

        [HttpPost("{id}/assign-companies")]
        public async Task<ActionResult> AssignCompanies(int id, [FromBody] List<int> companyIds)
        {
            // Note: This would need to be implemented in AuthenticationService
            return BadRequest(new { message = "Not implemented yet" });
        }
    }
}









