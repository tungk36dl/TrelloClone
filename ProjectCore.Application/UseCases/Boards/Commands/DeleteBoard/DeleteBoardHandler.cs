using Trello.Application.Interfaces;
using Trello.Domain.Exceptions;
using Trello.Domain.Interfaces.BoardRepository;

namespace Trello.Application.UseCases.Boards.Commands.DeleteBoard
{
    public sealed class DeleteBoardHandler
    {
        private readonly IBoardRepository _boardRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteBoardHandler(
            IBoardRepository boardRepository,
            IUnitOfWork unitOfWork)
        {
            _boardRepository = boardRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(
            DeleteBoardCommand command,
            CancellationToken cancellationToken)
        {
            var board = await _boardRepository.GetByIdAsync(
                command.BoardId,
                cancellationToken);

            if (board == null)
                throw new BoardNotFoundException(command.BoardId);

            _boardRepository.Remove(board);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
