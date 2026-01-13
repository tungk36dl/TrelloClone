using Trello.Application.Dtos.Permissions;
using Trello.Application.Mappings;
using Trello.Domain.Interfaces.PermissionRepository;

namespace Trello.Application.UseCases.Permissions.Queries.GetAllPermissions
{
    public class GetAllPermissionsHandler
    {
        private readonly IPermissionRepository _permissionRepository;

        public GetAllPermissionsHandler(IPermissionRepository permissionRepository)
        {
            _permissionRepository = permissionRepository;
        }

        public async Task<IEnumerable<PermissionDto>> Handle(CancellationToken cancellationToken = default)
        {
            var permissions = await _permissionRepository.GetAllAsync(cancellationToken);
            return permissions.Select(permission => PermissionMapper.ToDto(permission));
        }
    }
}
