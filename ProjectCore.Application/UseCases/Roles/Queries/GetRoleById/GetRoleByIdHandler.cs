using Trello.Application.Dtos.Roles;
using Trello.Application.Mappings;
using Trello.Domain.Exceptions;
using Trello.Domain.Interfaces.RoleRepository;

namespace Trello.Application.UseCases.Roles.Queries.GetRoleById
{
    public class GetRoleByIdHandler
    {
        private readonly IRoleRepository _roleRepository;

        public GetRoleByIdHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<RoleDto> Handle(
            GetRoleByIdQuery query,
            CancellationToken cancellationToken)
        {
            var role = await _roleRepository.GetByIdAsync(
                query.Id,
                cancellationToken);
            
            if (role is null)
                throw new RoleNotFoundException(query.Id);
            
            return RoleMapper.ToDto(role);
        }
    }
}
