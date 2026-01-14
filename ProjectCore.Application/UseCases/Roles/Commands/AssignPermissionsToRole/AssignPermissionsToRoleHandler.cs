using Trello.Application.Interfaces;
using Trello.Domain.Exceptions;
using Trello.Domain.Interfaces.RoleRepository;

namespace Trello.Application.UseCases.Roles.Commands.AssignPermissionsToRole
{
    public sealed class AssignPermissionsToRoleHandler
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AssignPermissionsToRoleHandler(
            IRoleRepository roleRepository,
            IUnitOfWork unitOfWork)
        {
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(AssignPermissionsToRoleCommand command, CancellationToken cancellationToken)
        {
            var role = await _roleRepository.GetByIdAsync(command.RoleId, cancellationToken);
            if (role == null)
            {
                throw new RoleNotFoundException(command.RoleId);
            }

            var currentPermissionIds = role.RolePermissions.Select(rp => rp.PermissionId).ToList();

            // Thay vì xóa tất cả và thêm lại, chỉ xóa những quyền không còn trong danh sách mới và thêm những quyền mới
            var permissionsToRemove = currentPermissionIds.Except(command.PermissionIds).ToList();
            foreach (var permissionId in permissionsToRemove)
            {
                role.RemovePermission(permissionId);
            }
            var permissionsToAdd = command.PermissionIds.Except(currentPermissionIds).ToList();
            foreach (var permissionId in permissionsToRemove)
            {
                role.AddPermission(permissionId, command.UpdatedBy);
            }
            role.SetUpdate(command.UpdatedBy);
            _roleRepository.Update(role);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

        }
    }
}