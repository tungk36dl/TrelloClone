using Microsoft.AspNetCore.Authorization;

namespace ProjectCore.Presentation.MVC.Authorization
{
    /// <summary>
    /// Attribute sử dụng Policy-based authorization
    /// Sử dụng: [PermissionPolicy("USER.CREATE")]
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class PermissionPolicyAttribute : AuthorizeAttribute
    {
        public PermissionPolicyAttribute(string permissionCode)
        {
            Policy = $"Permission:{permissionCode}";
        }
    }
}
