using Trello.Application.Dtos.Users;
using System.Security.Claims;

namespace Trello.Presentation.MVC.Authentication.Claims
{
    public interface IUserClaimsFactory
    {
        ClaimsPrincipal Create(AuthUserDto user);
    }

}
