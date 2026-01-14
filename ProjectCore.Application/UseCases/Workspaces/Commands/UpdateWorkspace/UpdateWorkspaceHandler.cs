using Trello.Application.Interfaces;
using Trello.Domain.Exceptions;
using Trello.Domain.Interfaces.WorkspaceRepository;

namespace Trello.Application.UseCases.Workspaces.Commands.UpdateWorkspace
{
    public sealed class UpdateWorkspaceHandler
    {
        private readonly IWorkspaceRepository _workspaceRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateWorkspaceHandler(
            IWorkspaceRepository workspaceRepository,
            IUnitOfWork unitOfWork)
        {
            _workspaceRepository = workspaceRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(
            UpdateWorkspaceCommand command,
            CancellationToken cancellationToken)
        {
            var workspace = await _workspaceRepository.GetByIdAsync(
                command.WorkspaceId,
                cancellationToken);

            if (workspace == null)
                throw new WorkspaceException($"Workspace with Id {command.WorkspaceId} not found.");

            workspace.UpdateDetails(
                command.Title,
                command.Description,
                command.UpdatedBy);

            _workspaceRepository.Update(workspace);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
