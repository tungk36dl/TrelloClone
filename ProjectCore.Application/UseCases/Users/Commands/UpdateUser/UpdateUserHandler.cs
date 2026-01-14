using Trello.Application.Interfaces;
using Trello.Domain.Entities;
using Trello.Domain.Exceptions;
using Trello.Domain.Interfaces.UserRepository;
using Trello.Domain.Interfaces.RoleRepository;
using Trello.Domain.ValueObjects.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trello.Application.UseCases.Users.Commands.UpdateUser
{
    public sealed class UpdateUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateUserHandler(IUserRepository userRepository, IRoleRepository roleRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateUserCommand command, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(command.Id, cancellationToken);
            if (user == null)
            {
                throw new UserNotFoundException();
            }

            Gender? gender = null;
            if (!string.IsNullOrEmpty(command.Gender))
            {
                if (Enum.TryParse<Gender>(command.Gender, out var g))
                {
                    gender = g;
                }
            }

            // Using standard domain types as per UpdateProfile signature
            // public void UpdateProfile(FullName? fullName, PhoneNumber? phoneNumber, Gender? gender, DateOnly? dateOfBirth, string? address, Avatar? avatar, Guid updatedBy)
            
            user.UpdateProfile(
                command.FullName != null ? new FullName(command.FullName) : null,
                command.PhoneNumber != null ? new PhoneNumber(command.PhoneNumber) : null,
                gender,
                command.DateOfBirth,
                command.Address,
                command.AvatarUrl != null ? Avatar.FromUrl(command.AvatarUrl) : null,
                command.UpdatedBy
            );

            // Handle role assignment
            if (command.RoleIds != null && command.RoleIds.Any())
            {
                // Get current role IDs
                var currentRoleIds = user.UserRoles.Select(ur => ur.RoleId).ToList();
                
                // Remove roles that are not in the new list
                var rolesToRemove = currentRoleIds.Except(command.RoleIds).ToList();
                foreach (var roleId in rolesToRemove)
                {
                    try
                    {
                        user.RemoveRole(roleId);
                    }
                    catch (UserMustHaveAtLeastOneRoleException)
                    {
                        // Skip if it's the last role
                    }
                }
                
                // Add new roles
                foreach (var roleId in command.RoleIds)
                {
                    // Validate role exists
                    var role = await _roleRepository.GetByIdAsync(roleId, cancellationToken);
                    if (role == null)
                    {
                        throw new Exception($"Role với ID {roleId} không tồn tại.");
                    }
                    
                    // Assign role if not already assigned
                    if (!currentRoleIds.Contains(roleId))
                    {
                        user.AssignRole(roleId, command.UpdatedBy);
                    }
                }
            }

            _userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
