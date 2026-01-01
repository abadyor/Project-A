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
    public class PermissionsController : ControllerBase
    {
        private readonly IAsyncRepository<Permission> _permissionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PermissionsController(IAsyncRepository<Permission> permissionRepository, IUnitOfWork unitOfWork)
        {
            _permissionRepository = permissionRepository;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<PermissionDto>>> GetAll()
        {
            // Check if user has "View Permissions" permission
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized("Invalid user");
            }

            // Simple permission check - for now, only allow admin (user id 1)
            if (userId != 1)
            {
                return StatusCode(403, "Insufficient permissions");
            }

            var permissions = await _permissionRepository.ListAllAsync();
            var result = permissions.Select(p => new PermissionDto
            {
                Id = p.Id,
                PermissionName = p.PermissionName,
                Description = p.Description,
                Module = p.Module.ToString(),
                PermissionType = p.PermissionType.ToString(),
                Resource = p.Resource
            });

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<PermissionDto>> Create(CreatePermissionDto request)
        {
            // Check if user has permission to create permissions
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized("Invalid user");
            }

            // Only allow admin (user id 1) to create permissions
            if (userId != 1)
            {
                return StatusCode(403, "Insufficient permissions to create permissions");
            }

            var permission = new Permission
            {
                PermissionName = request.PermissionName,
                Description = request.Description,
                Module = Enum.Parse<ModuleType>(request.Module),
                PermissionType = Enum.Parse<PermissionType>(request.PermissionType),
                Resource = request.Resource,
                CreatedAt = DateTime.UtcNow
            };

            _permissionRepository.Add(permission);
            await _unitOfWork.SaveChangesAsync();

            var result = new PermissionDto
            {
                Id = permission.Id,
                PermissionName = permission.PermissionName,
                Description = permission.Description,
                Module = permission.Module.ToString(),
                PermissionType = permission.PermissionType.ToString(),
                Resource = permission.Resource
            };

            return CreatedAtAction(nameof(GetAll), new { id = permission.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdatePermissionDto request)
        {
            // Check if user has permission to update permissions
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized("Invalid user");
            }

            // Only allow admin (user id 1) to update permissions
            if (userId != 1)
            {
                return StatusCode(403, "Insufficient permissions to update permissions");
            }

            var permission = await _permissionRepository.GetByIdAsync(id);
            if (permission == null)
            {
                return NotFound("Permission not found");
            }

            permission.PermissionName = request.PermissionName;
            permission.Description = request.Description;
            permission.Module = Enum.Parse<ModuleType>(request.Module);
            permission.PermissionType = Enum.Parse<PermissionType>(request.PermissionType);
            permission.Resource = request.Resource;

            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            // Check if user has permission to delete permissions
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized("Invalid user");
            }

            // Only allow admin (user id 1) to delete permissions
            if (userId != 1)
            {
                return StatusCode(403, "Insufficient permissions to delete permissions");
            }

            var permission = await _permissionRepository.GetByIdAsync(id);
            if (permission == null)
            {
                return NotFound("Permission not found");
            }

            _permissionRepository.Delete(permission);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}









