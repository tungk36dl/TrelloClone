using Trello.Application.Dtos.Users;
using Trello.Domain.Entities;

namespace Trello.Presentation.MVC.Authentication.SignIn
{
    public interface ICookieSignInService
    {
        Task SignInAsync(AuthUserDto user);
        Task SignOutAsync();
    }

}
