using Trello.Application.Interfaces;
using Trello.Domain.Exceptions;
using Trello.Domain.Interfaces.WorkspaceRepository;

namespace Trello.Application.UseCases.Workspaces.Commands.DeleteWorkspace
{
    public sealed class DeleteWorkspaceHandler
    {
        private readonly IWorkspaceRepository _workspaceRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteWorkspaceHandler(
            IWorkspaceRepository workspaceRepository,
            IUnitOfWork unitOfWork)
        {
            _workspaceRepository = workspaceRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(
            DeleteWorkspaceCommand command,
            CancellationToken cancellationToken)
        {
            var workspace = await _workspaceRepository.GetByIdAsync(
                command.WorkspaceId,
                cancellationToken);

            if (workspace == null)
                throw new WorkspaceException($"Workspace with Id {command.WorkspaceId} not found.");

            _workspaceRepository.Remove(workspace);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
