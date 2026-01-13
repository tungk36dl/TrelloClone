using Microsoft.AspNetCore.Authorization;
using ProjectCore.Application.Interfaces;
using ProjectCore.Domain.ValueObjects.Permission;
using System.Security.Claims;

namespace ProjectCore.Presentation.MVC.Authorization
{
    /// <summary>
    /// Handler kiểm tra quyền truy cập:
    /// 1. Lấy UserId từ Claims
    /// 2. Query UserRole -> RolePermission -> Permission từ database
    /// 3. Kiểm tra xem user có permission cần thiết không
    /// 4. Trả về Success hoặc Fail (403)
    /// </summary>
    public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionAuthorizationRequirement>
    {
        private readonly IPermissionQueryRepository _permissionQueryRepository;

        public PermissionAuthorizationHandler(
            IPermissionQueryRepository permissionQueryRepository)
        {
            _permissionQueryRepository = permissionQueryRepository;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionAuthorizationRequirement requirement)
        {
            // Lấy UserId từ Claims
            var userIdClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (string.IsNullOrEmpty(userIdClaim) || 
                !Guid.TryParse(userIdClaim, out var userId))
            {
                // User chưa đăng nhập hoặc không có UserId trong claims
                context.Fail();
                return;
            }

            // Query permissions từ database: UserRole -> RolePermission -> Permission
            var userPermissions = await _permissionQueryRepository
                .GetPermissionsByUserIdAsync(userId, CancellationToken.None);

            // Kiểm tra xem user có permission cần thiết không
            var requiredPermission = new PermissionCode(requirement.PermissionCode);
            var hasPermission = userPermissions.Any(p => 
                p.Value.Equals(requiredPermission.Value, StringComparison.OrdinalIgnoreCase));

            if (hasPermission)
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail();
            }
        }
    }
}
