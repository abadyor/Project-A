using Microsoft.AspNetCore.Authorization;

namespace AnasSert.Accounting.API.Authorization
{
    public class HasPermissionAttribute : AuthorizeAttribute
    {
        public HasPermissionAttribute(string permission) : base()
        {
            Policy = $"{PermissionPolicyPrefix}{permission}";
        }

        public const string PermissionPolicyPrefix = "Permission.";
    }
}