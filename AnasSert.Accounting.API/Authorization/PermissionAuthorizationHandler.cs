using System.Security.Claims;
using AnasSert.Accounting.Application.Interfaces;
using AnasSert.Accounting.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace AnasSert.Accounting.API.Authorization
{
    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IAsyncRepository<User> _userRepository;
        private readonly IAsyncRepository<UserRole> _userRoleRepository;
        private readonly IAsyncRepository<RolePermission> _rolePermissionRepository;

        public PermissionAuthorizationHandler(
            IAsyncRepository<User> userRepository,
            IAsyncRepository<UserRole> userRoleRepository,
            IAsyncRepository<RolePermission> rolePermissionRepository)
        {
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _rolePermissionRepository = rolePermissionRepository;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            if (context.User.Identity?.IsAuthenticated != true)
            {
                return;
            }

            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return;
            }

            // Check if user has the required permission through their roles
            var hasPermission = await HasPermissionAsync(userId, requirement.Permission);
            if (hasPermission)
            {
                context.Succeed(requirement);
            }
        }

        private async Task<bool> HasPermissionAsync(int userId, string permissionName)
        {
            // Get user's roles
            var userRoles = await _userRoleRepository.ListAllAsync();
            var roleIds = userRoles
                .Where(ur => ur.UserId == userId && ur.IsActive && !ur.IsDeleted)
                .Select(ur => ur.RoleId)
                .ToList();

            if (!roleIds.Any())
            {
                return false;
            }

            // Check if any of the user's roles have the required permission
            var rolePermissions = await _rolePermissionRepository.ListAllAsync();
            var hasPermission = rolePermissions
                .Any(rp => roleIds.Contains(rp.RoleId) &&
                          rp.IsGranted &&
                          !rp.IsDeleted &&
                          rp.Permission != null &&
                          rp.Permission.PermissionName == permissionName);

            return hasPermission;
        }
    }
}