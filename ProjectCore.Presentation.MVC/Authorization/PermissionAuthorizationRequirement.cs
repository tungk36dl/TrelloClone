using Microsoft.AspNetCore.Authorization;

namespace ProjectCore.Presentation.MVC.Authorization
{
    /// <summary>
    /// Requirement để kiểm tra quyền truy cập dựa trên PermissionCode
    /// </summary>
    public sealed class PermissionAuthorizationRequirement : IAuthorizationRequirement
    {
        public string PermissionCode { get; }

        public PermissionAuthorizationRequirement(string permissionCode)
        {
            PermissionCode = permissionCode ?? throw new ArgumentNullException(nameof(permissionCode));
        }
    }
}
