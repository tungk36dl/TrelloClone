using Trello.Application.Interfaces;
using Trello.Domain.Entities;
using Trello.Domain.Interfaces.WorkspaceRepository;

namespace Trello.Application.UseCases.Workspaces.Commands.CreateWorkspace
{
    public sealed class CreateWorkspaceHandler
    {
        private readonly IWorkspaceRepository _workspaceRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateWorkspaceHandler(
            IWorkspaceRepository workspaceRepository,
            IUnitOfWork unitOfWork)
        {
            _workspaceRepository = workspaceRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(
            CreateWorkspaceCommand command,
            CancellationToken cancellationToken)
        {
            var workspace = new Workspace(
                Guid.NewGuid(),
                command.Title,
                false,
                command.OwnerId,
                command.Description);

            await _workspaceRepository.AddAsync(workspace, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return workspace.Id;
        }
    }
}
