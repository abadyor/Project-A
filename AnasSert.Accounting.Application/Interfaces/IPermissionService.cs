using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Interfaces
{
    public interface IPermissionService
    {
        Task<bool> HasPermissionAsync(int userId, ModuleType module, PermissionType permissionType, string? resource = null);
        Task<IReadOnlyList<Permission>> GetUserPermissionsAsync(int userId);
        Task<IReadOnlyList<string>> GetUserPermissionStringsAsync(int userId);
        Task<bool> HasAnyPermissionAsync(int userId, params string[] permissions);
        Task<bool> HasAllPermissionsAsync(int userId, params string[] permissions);
    }
}