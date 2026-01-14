using Trello.Application.Dtos.Workspaces;
using Trello.Application.Mappings;
using Trello.Domain.Interfaces.WorkspaceRepository;

namespace Trello.Application.UseCases.Workspaces.Queries.GetDataWorkspaces
{
    public sealed class GetDataWorkspacesHandler
    {
        private readonly IWorkspaceRepository _workspaceRepository;

        public GetDataWorkspacesHandler(IWorkspaceRepository workspaceRepository)
        {
            _workspaceRepository = workspaceRepository;
        }

        public async Task<(IEnumerable<WorkspaceDto> Data, int TotalCount)> Handle(
            GetDataWorkspacesQuery query,
            CancellationToken cancellationToken)
        {
            var result = await _workspaceRepository.GetDataByMemberAsync(
                query.UserId,
                query.TitleFilter,
                cancellationToken);

            var data = result.Data.Select(WorkspaceMapper.ToDto);
            return (data, result.TotalCount);
        }
    }
}
