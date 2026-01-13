using Trello.Application.Dtos.Users;
using Trello.Application.Mappings;
using Trello.Domain.Exceptions;
using Trello.Domain.Interfaces.UserRepository;

namespace Trello.Application.UseCases.Users.Queries.GetUserById
{
    public class GetUserByIdHandler
    {
        private readonly IUserRepository _userRepository;
        public GetUserByIdHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<UserDto> Handle(
            GetUserByIdQuery query,
            CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(
                query.UserId,
                cancellationToken);
            if (user is null)
                throw new UserNotFoundException();
            return UserMapper.ToDto(user);
        }

    }
}
