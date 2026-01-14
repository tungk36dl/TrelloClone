using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trello.Domain.Exceptions;
using Trello.Domain.Interfaces.UserRepository;
using Trello.Domain.ValueObjects.User;

namespace Trello.Application.UseCases.Users.Commands.UpdateAccount
{
    public sealed class UpdateAccountHandler
    {
        private readonly IUserRepository _userRepository;
        public UpdateAccountHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task Handle(UpdateAccountCommand command, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(command.UserId, cancellationToken);
            if (user == null)
            {
                throw new UserNotFoundException();
            }
            user.UpdateAccount(new UserName(command.UserName), new Email(command.Email), command.Password, command.UpdatedBy);
            _userRepository.Update(user);
        }
    }
}
