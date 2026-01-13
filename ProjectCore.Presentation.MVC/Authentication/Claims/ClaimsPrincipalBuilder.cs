using Microsoft.AspNetCore.Authentication.Cookies;
using Trello.Application.UseCases.Users.Commands.Login;
using System.Security.Claims;


namespace Trello.Presentation.MVC.Authentication.Claims
{
    public static class ClaimsPrincipalBuilder
    {
        public static ClaimsPrincipal Build(LoginUserResult user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.Email)
            };

            // Không lưu Permission vào Claims để giảm kích thước cookie
            //foreach (var permission in user.Permissions)
            //{
            //    claims.Add(new Claim("permission", permission));
            //}

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            return new ClaimsPrincipal(identity);
        }
    }

}
