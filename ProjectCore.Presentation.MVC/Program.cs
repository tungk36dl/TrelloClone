using DotNetEnv;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Trello.Application;
using Trello.Application.Common.Security;
using Trello.Application.UseCases.Permissions.Scan;
using Trello.Application.UseCases.SeedData;
using Trello.Infrastructure;
using Trello.Infrastructure.Security;
using Trello.Presentation.MVC.Authentication.Claims;
using Trello.Presentation.MVC.Authentication.SignIn;
using Trello.Presentation.MVC.Authorization;
using Trello.Presentation.MVC.Helpers.Options;
using Trello.Presentation.MVC.Permissions;

// Load .env file nếu có
Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.Configure<CookieAuthOption>(builder.Configuration.GetSection("CookieAuth"));

builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        var cookieAuthConfig =
    builder.Configuration
           .GetSection("CookieAuth")
           .Get<CookieAuthOption>();
        if (cookieAuthConfig == null)
        {
            throw new InvalidOperationException("CookieAuth configuration section is missing.");
        }
        // Cho phép truy cập các trang đăng nhập và truy cập bị từ chối mà không cần xác thực
        // ĐỊnh nghĩa view điều hướng trong AccountController
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(cookieAuthConfig.Expire);
        // SlidingExpiration là true để làm mới thời gian sống cookie khi người dùng hoạt động
        options.SlidingExpiration = true;
        // HttpOnly và SecurePolicy để tăng cường bảo mật
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        // SameSite là Lax để ngăn chặn một số cuộc tấn công CSRF
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.Name = ".Trello.Auth";
    });

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
builder.Services.AddScoped<IPermissionScanner, MvcPermissionScanner>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IUserClaimsFactory, UserClaimsFactory>();
builder.Services.AddScoped<ICookieSignInService, CookieSignInService>();

// Đăng ký Authorization với Permission Handler
//builder.Services.AddAuthorization(options =>
//{
//    // Có thể đăng ký các policy cụ thể ở đây nếu cần
//    // Ví dụ: options.AddPolicy("PERMISSION_MANAGE", policy => 
//    //     policy.Requirements.Add(new PermissionAuthorizationRequirement("PERMISSION.MANAGE")));
//});

// Đăng ký PermissionAuthorizationHandler
builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();

var app = builder.Build();

// Seed dữ liệu tự động khi app start lần đầu
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var seedDataHandler = services.GetRequiredService<SeedDataHandler>();
        await seedDataHandler.SeedAsync();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Lỗi khi seed dữ liệu khi khởi động ứng dụng");
        throw;
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
