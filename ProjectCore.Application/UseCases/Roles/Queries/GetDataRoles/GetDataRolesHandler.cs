using Trello.Application.Common.Models;
using Trello.Application.Dtos.Roles;
using Trello.Application.Mappings;
using Trello.Domain.Interfaces.RoleRepository;

namespace Trello.Application.UseCases.Roles.Queries.GetDataRoles
{
    public class GetDataRolesHandler
    {
        private readonly IRoleRepository _roleRepository;

        public GetDataRolesHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<PagedResult<RoleDto>> Handle(
            RoleSearch search, 
            CancellationToken cancellationToken)
        {
            var (roles, count) = await _roleRepository.GetDataAsync(search, cancellationToken);
            var roleDtos = roles.Select(RoleMapper.ToDto).ToList();
            return new PagedResult<RoleDto>(roleDtos, count, search.Page, search.PageSize);
        }
    }
}
