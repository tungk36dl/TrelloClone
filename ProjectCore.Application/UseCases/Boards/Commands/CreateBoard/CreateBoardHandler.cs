using Trello.Application.Interfaces;
using Trello.Domain.Entities;
using Trello.Domain.Exceptions;
using Trello.Domain.Interfaces.BoardRepository;
using Trello.Domain.Interfaces.WorkspaceRepository;

namespace Trello.Application.UseCases.Boards.Commands.CreateBoard
{
    public sealed class CreateBoardHandler
    {
        private readonly IBoardRepository _boardRepository;
        private readonly IWorkspaceRepository _workspaceRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateBoardHandler(
            IBoardRepository boardRepository,
            IWorkspaceRepository workspaceRepository,
            IUnitOfWork unitOfWork)
        {
            _boardRepository = boardRepository;
            _workspaceRepository = workspaceRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(
            CreateBoardCommand command,
            CancellationToken cancellationToken)
        {
            // Validate workspace exists
            if (!await _workspaceRepository.ExistsAsync(command.WorkspaceId, cancellationToken))
                throw new WorkspaceException($"Workspace with Id {command.WorkspaceId} not found.");

            var board = new Board(
                Guid.NewGuid(),
                command.WorkspaceId,
                command.Title,
                command.CreatorId,
                command.Visibility);

            if (!string.IsNullOrWhiteSpace(command.Description))
            {
                board.UpdateDetails(
                    command.Title,
                    command.Description,
                    command.Visibility,
                    null,
                    command.CreatorId);
            }

            await _boardRepository.AddAsync(board, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return board.Id;
        }
    }
}
