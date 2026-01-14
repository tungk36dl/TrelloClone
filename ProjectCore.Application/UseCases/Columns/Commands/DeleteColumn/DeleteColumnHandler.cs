using Trello.Application.Interfaces;
using Trello.Domain.Interfaces.BoardRepository;
using Trello.Domain.Interfaces.ColumnRepository;

namespace Trello.Application.UseCases.Columns.Commands.DeleteColumn
{
    public sealed class DeleteColumnHandler
    {
        private readonly IColumnRepository _columnRepository;
        private readonly IBoardRepository _boardRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteColumnHandler(
            IColumnRepository columnRepository,
            IBoardRepository boardRepository,
            IUnitOfWork unitOfWork)
        {
            _columnRepository = columnRepository;
            _boardRepository = boardRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(
            DeleteColumnCommand command,
            CancellationToken cancellationToken)
        {
            var column = await _columnRepository.GetColumnByIdAsync(
                command.ColumnId,
                cancellationToken);

            if (column == null)
                throw new InvalidOperationException($"Column with Id {command.ColumnId} not found.");

            // Remove column from board's order
            var board = await _boardRepository.GetByIdAsync(
                column.BoardId,
                cancellationToken);

            if (board != null)
            {
                board.RemoveColumn(column.Id, command.DeletedBy);
                _boardRepository.Update(board);
            }

            _columnRepository.Remove(column);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
