using Trello.Application.Dtos.Workspaces;
using Trello.Application.Mappings;
using Trello.Domain.Exceptions;
using Trello.Domain.Interfaces.WorkspaceRepository;

namespace Trello.Application.UseCases.Workspaces.Queries.GetWorkspaceById
{
    public sealed class GetWorkspaceByIdHandler
    {
        private readonly IWorkspaceRepository _workspaceRepository;

        public GetWorkspaceByIdHandler(IWorkspaceRepository workspaceRepository)
        {
            _workspaceRepository = workspaceRepository;
        }

        public async Task<WorkspaceDto> Handle(
            GetWorkspaceByIdQuery query,
            CancellationToken cancellationToken)
        {
            var workspace = await _workspaceRepository.GetByIdAsync(
                query.WorkspaceId,
                cancellationToken);

            if (workspace == null)
                throw new WorkspaceException($"Workspace with Id {query.WorkspaceId} not found.");

            return WorkspaceMapper.ToDto(workspace);
        }
    }
}
