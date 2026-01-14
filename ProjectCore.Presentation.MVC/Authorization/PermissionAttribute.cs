using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Trello.Presentation.MVC.Authorization
{
    /// <summary>
    /// Attribute để đánh dấu action cần quyền cụ thể
    /// Sử dụng: [Permission("USER", "CREATE")]
    /// Luồng: HTTP Request -> Cookie Auth -> Claims -> Authorization Filter -> Query DB -> Check Permission -> Allow/403
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class PermissionAttribute : Attribute, IAsyncAuthorizationFilter
    {
        public string Module { get; }
        public string Action { get; }
        private string PermissionCode => $"{Module}.{Action}".ToUpper(); 

        public PermissionAttribute(string module, string action)
        {
            Module = module ?? throw new ArgumentNullException(nameof(module));
            Action = action ?? throw new ArgumentNullException(nameof(action));
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            // Nếu action đã được đánh dấu [AllowAnonymous], bỏ qua kiểm tra
            if (context.ActionDescriptor.EndpointMetadata
                .Any(m => m is Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute))
            {
                return;
            }

            // Kiểm tra xem user đã đăng nhập chưa
            // Nếu chưa đăng nhập, chuyển hướng đến trang Login
            if (!context.HttpContext.User.Identity?.IsAuthenticated ?? true)
            {
                context.Result = new RedirectToActionResult(
                    "Login", 
                    "Account", 
                    new { returnUrl = context.HttpContext.Request.Path });
                return;
            }

            // Sử dụng Authorization Service để kiểm tra permission
            // IAuthorizationService là dịch vụ tích hợp sẵn của ASP.NET Core
            // Nó sẽ gọi các AuthorizationHandler tương ứng
            // Tạo một PermissionAuthorizationHandler kế thừa từ AuthorizationHandler<PermissionAuthorizationRequirement> 
            // vả override phương thức HandleRequirementAsync để thực hiện logic kiểm tra permission
            // Service này sẽ gọi PermissionAuthorizationHandler
            // Handler sẽ: Lấy UserId từ Claims -> Query DB -> Check Permission
            var authorizationService = context.HttpContext.RequestServices
                .GetRequiredService<IAuthorizationService>();

            var requirement = new PermissionAuthorizationRequirement(PermissionCode);
            var authResult = await authorizationService
                .AuthorizeAsync(context.HttpContext.User, null, requirement);

            if (!authResult.Succeeded)
            {
                // Trả về 403 Forbidden
                context.Result = new StatusCodeResult(403);
            }
        }
    }
}
