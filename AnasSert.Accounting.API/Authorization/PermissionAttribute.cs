using Microsoft.AspNetCore.Authorization;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.API.Authorization
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class PermissionAttribute : AuthorizeAttribute
    {
        public PermissionAttribute(ModuleType module, PermissionType permissionType, string? resource = null)
        {
            Policy = $"{module}:{permissionType}{(resource != null ? $":{resource}" : "")}";
        }

        public PermissionAttribute(string policy)
        {
            Policy = policy;
        }
    }
}