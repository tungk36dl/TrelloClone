using Trello.Application.Interfaces;
using Trello.Domain.Exceptions;
using Trello.Domain.Interfaces.BoardRepository;

namespace Trello.Application.UseCases.Boards.Commands.UpdateBoard
{
    public sealed class UpdateBoardHandler
    {
        private readonly IBoardRepository _boardRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateBoardHandler(
            IBoardRepository boardRepository,
            IUnitOfWork unitOfWork)
        {
            _boardRepository = boardRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(
            UpdateBoardCommand command,
            CancellationToken cancellationToken)
        {
            var board = await _boardRepository.GetByIdAsync(
                command.BoardId,
                cancellationToken);

            if (board == null)
                throw new BoardNotFoundException(command.BoardId);

            board.UpdateDetails(
                command.Title,
                command.Description,
                command.Visibility,
                command.Background,
                command.UpdatedBy);

            _boardRepository.Update(board);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
