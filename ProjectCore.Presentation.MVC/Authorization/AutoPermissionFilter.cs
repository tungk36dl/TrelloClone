using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ProjectCore.Presentation.MVC.Authorization
{
    /// <summary>
    /// Filter tự động kiểm tra permission dựa trên tên Controller và Action
    /// Format: {ControllerName}.{ActionName} (ví dụ: USER.CREATE, ROLE.INDEX)
    /// Áp dụng cho tất cả các action trừ khi được đánh dấu [AllowAnonymous] hoặc [Permission] cụ thể
    /// </summary>
    public sealed class AutoPermissionFilter : IAsyncAuthorizationFilter
    {
        private readonly IAuthorizationService _authorizationService;

        public AutoPermissionFilter(IAuthorizationService authorizationService)
        {
            _authorizationService = authorizationService;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            // Bỏ qua nếu đã có [AllowAnonymous]
            if (context.ActionDescriptor.EndpointMetadata
                .Any(m => m is Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute))
            {
                return;
            }

            // Bỏ qua nếu action đã có [Permission] attribute cụ thể
            if (context.ActionDescriptor.EndpointMetadata
                .Any(m => m is PermissionAttribute))
            {
                return;
            }

            // Kiểm tra xem user đã đăng nhập chưa
            if (!context.HttpContext.User.Identity?.IsAuthenticated ?? true)
            {
                // Chỉ redirect nếu không phải là action Login
                var controllerName1 = context.RouteData.Values["controller"]?.ToString();
                var actionName1 = context.RouteData.Values["action"]?.ToString();
                
                if (controllerName1 != "Account" || actionName1 != "Login")
                {
                    context.Result = new RedirectToActionResult(
                        "Login",
                        "Account",
                        new { returnUrl = context.HttpContext.Request.Path });
                }
                return;
            }

            // Tự động tạo permission code từ controller và action name
            var controllerName = context.RouteData.Values["controller"]?.ToString() ?? "";
            var actionName = context.RouteData.Values["action"]?.ToString() ?? "";
            
            // Loại bỏ "Controller" suffix nếu có
            if (controllerName.EndsWith("Controller", StringComparison.OrdinalIgnoreCase))
            {
                controllerName = controllerName.Substring(0, controllerName.Length - 10);
            }

            var permissionCode = $"{controllerName}.{actionName}".ToUpper();

            // Kiểm tra permission
            var requirement = new PermissionAuthorizationRequirement(permissionCode);
            var authResult = await _authorizationService
                .AuthorizeAsync(context.HttpContext.User, null, requirement);

            if (!authResult.Succeeded)
            {
                // Trả về 403 Forbidden
                context.Result = new StatusCodeResult(403);
            }
        }
    }
}
