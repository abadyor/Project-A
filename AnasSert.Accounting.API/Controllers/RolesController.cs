using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnasSert.Accounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RolesController : BaseController<Role, RoleDto, CreateRoleDto, UpdateRoleDto>
    {
        private readonly IAsyncRepository<RolePermission> _rolePermissionRepository;
        private readonly IAsyncRepository<Permission> _permissionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RolesController(
            IGenericService<Role, RoleDto, CreateRoleDto, UpdateRoleDto> service,
            IAsyncRepository<RolePermission> rolePermissionRepository,
            IAsyncRepository<Permission> permissionRepository,
            IUnitOfWork unitOfWork) : base(service)
        {
            _rolePermissionRepository = rolePermissionRepository;
            _permissionRepository = permissionRepository;
            _unitOfWork = unitOfWork;
        }

        [HttpPost("{roleId}/permissions/{permissionId}")]
        public async Task<IActionResult> AssignPermission(int roleId, int permissionId)
        {
            // Check if role exists
            var role = await _service.GetByIdAsync(roleId);
            if (role == null) return NotFound("Role not found");

            // Check if permission exists
            var permission = await _permissionRepository.GetByIdAsync(permissionId);
            if (permission == null) return NotFound("Permission not found");

            // Check if role already has this permission
            var existingRolePermission = (await _rolePermissionRepository.ListAllAsync())
                .FirstOrDefault(rp => rp.RoleId == roleId && rp.PermissionId == permissionId && !rp.IsDeleted);

            if (existingRolePermission != null)
                return BadRequest("Role already has this permission");

            var rolePermission = new RolePermission
            {
                RoleId = roleId,
                PermissionId = permissionId,
                IsGranted = true,
                CreatedAt = DateTime.UtcNow
            };

            _rolePermissionRepository.Add(rolePermission);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { message = "Permission assigned to role successfully" });
        }

        [HttpPut("{roleId}/permissions")]
        public async Task<IActionResult> UpdateRolePermissions(int roleId, UpdateRolePermissionsDto dto)
        {
            // Check if role exists
            var role = await _service.GetByIdAsync(roleId);
            if (role == null) return NotFound("Role not found");

            // Validate all permission IDs exist
            var allPermissions = await _permissionRepository.ListAllAsync();
            var existingPermissionIds = allPermissions.Select(p => p.Id).ToHashSet();

            foreach (var permissionId in dto.PermissionIds)
            {
                if (!existingPermissionIds.Contains(permissionId))
                    return BadRequest($"Permission with ID {permissionId} does not exist");
            }

            // Get current role permissions
            var currentRolePermissions = (await _rolePermissionRepository.ListAllAsync())
                .Where(rp => rp.RoleId == roleId && !rp.IsDeleted)
                .ToList();

            var currentPermissionIds = currentRolePermissions.Select(rp => rp.PermissionId).ToHashSet();

            // Determine permissions to add and remove
            var permissionsToAdd = dto.PermissionIds.Except(currentPermissionIds).ToList();
            var permissionsToRemove = currentPermissionIds.Except(dto.PermissionIds).ToList();

            // Add new permissions
            foreach (var permissionId in permissionsToAdd)
            {
                var rolePermission = new RolePermission
                {
                    RoleId = roleId,
                    PermissionId = permissionId,
                    IsGranted = true,
                    CreatedAt = DateTime.UtcNow
                };
                _rolePermissionRepository.Add(rolePermission);
            }

            // Remove permissions that are no longer assigned
            foreach (var rp in currentRolePermissions.Where(rp => permissionsToRemove.Contains(rp.PermissionId)))
            {
                rp.IsDeleted = true;
                rp.DeletedAt = DateTime.UtcNow;
                _rolePermissionRepository.Update(rp);
            }

            await _unitOfWork.SaveChangesAsync();

            return Ok(new { message = $"Role permissions updated successfully. Added: {permissionsToAdd.Count}, Removed: {permissionsToRemove.Count}" });
        }

        [HttpDelete("{roleId}/permissions/{permissionId}")]
        public async Task<IActionResult> RemovePermission(int roleId, int permissionId)
        {
            // Check if role exists
            var role = await _service.GetByIdAsync(roleId);
            if (role == null) return NotFound("Role not found");

            // Find the role permission
            var rolePermission = (await _rolePermissionRepository.ListAllAsync())
                .FirstOrDefault(rp => rp.RoleId == roleId && rp.PermissionId == permissionId && !rp.IsDeleted);

            if (rolePermission == null)
                return BadRequest("Role does not have this permission");

            rolePermission.IsDeleted = true;
            rolePermission.DeletedAt = DateTime.UtcNow;
            _rolePermissionRepository.Update(rolePermission);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { message = "Permission removed from role successfully" });
        }
    }
}









