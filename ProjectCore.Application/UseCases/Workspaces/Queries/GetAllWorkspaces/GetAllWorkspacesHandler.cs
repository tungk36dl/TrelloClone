using Trello.Application.Dtos.Workspaces;
using Trello.Application.Mappings;
using Trello.Domain.Interfaces.WorkspaceRepository;

namespace Trello.Application.UseCases.Workspaces.Queries.GetAllWorkspaces
{
    public sealed class GetAllWorkspacesHandler
    {
        private readonly IWorkspaceRepository _workspaceRepository;

        public GetAllWorkspacesHandler(IWorkspaceRepository workspaceRepository)
        {
            _workspaceRepository = workspaceRepository;
        }

        public async Task<IEnumerable<WorkspaceDto>> Handle(
            GetAllWorkspacesQuery query,
            CancellationToken cancellationToken)
        {
            var workspaces = await _workspaceRepository.GetAllAsync(cancellationToken);
            return workspaces.Select(WorkspaceMapper.ToDto);
        }
    }
}
