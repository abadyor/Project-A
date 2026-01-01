using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : BaseController<User, UserDto, CreateUserDto, UpdateUserDto>
    {
        private readonly IAsyncRepository<UserRole> _userRoleRepository;
        private readonly IAsyncRepository<Role> _roleRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UsersController(
            IGenericService<User, UserDto, CreateUserDto, UpdateUserDto> service,
            IAsyncRepository<UserRole> userRoleRepository,
            IAsyncRepository<Role> roleRepository,
            IUnitOfWork unitOfWork) : base(service)
        {
            _userRoleRepository = userRoleRepository;
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
        }

        [HttpPost("{userId}/roles/{roleId}")]
        public async Task<IActionResult> AssignRole(int userId, int roleId)
        {
            var user = await _service.GetByIdAsync(userId);
            if (user == null) return NotFound("User not found");

            var role = await _roleRepository.GetByIdAsync(roleId);
            if (role == null) return NotFound("Role not found");

            // Check if user already has this role
            var existingUserRole = (await _userRoleRepository.ListAllAsync())
                .FirstOrDefault(ur => ur.UserId == userId && ur.RoleId == roleId && !ur.IsDeleted);

            if (existingUserRole != null)
                return BadRequest("User already has this role");

            var userRole = new UserRole
            {
                UserId = userId,
                RoleId = roleId,
                IsActive = true,
                AssignedDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            _userRoleRepository.Add(userRole);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { message = "Role assigned successfully" });
        }
    }
}









