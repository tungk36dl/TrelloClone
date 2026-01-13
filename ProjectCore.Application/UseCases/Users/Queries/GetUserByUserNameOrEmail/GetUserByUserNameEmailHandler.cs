using Trello.Application.Dtos.Users;
using Trello.Application.Mappings;
using Trello.Domain.Interfaces.UserRepository;

namespace Trello.Application.UseCases.Users.Queries.GetUserByUserNameOrEmail
{
    public class GetUserByUserNameEmailHandler
    {
         private readonly IUserRepository _userRepository;
        public GetUserByUserNameEmailHandler(IUserRepository userRepository)
        {
             _userRepository = userRepository;
        }
        public async Task<UserDto> Handle(
            GetUserByUserNameOrEmailQuery query,
            CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByUserNameOrEmailAsync(
                query.UserNameOrEmail,
                cancellationToken);
            if (user is null)
                throw new Exception("User not found");
            return UserMapper.ToDto(user);
        }
    }
}
