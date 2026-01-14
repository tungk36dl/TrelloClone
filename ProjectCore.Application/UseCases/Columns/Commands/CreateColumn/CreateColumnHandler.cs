using Trello.Application.Interfaces;
using Trello.Domain.Entities;
using Trello.Domain.Exceptions;
using Trello.Domain.Interfaces.BoardRepository;
using Trello.Domain.Interfaces.ColumnRepository;

namespace Trello.Application.UseCases.Columns.Commands.CreateColumn
{
    public sealed class CreateColumnHandler
    {
        private readonly IBoardRepository _boardRepository;
        private readonly IColumnRepository _columnRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateColumnHandler(
            IBoardRepository boardRepository,
            IColumnRepository columnRepository,
            IUnitOfWork unitOfWork)
        {
            _boardRepository = boardRepository;
            _columnRepository = columnRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(
            CreateColumnCommand command,
            CancellationToken cancellationToken)
        {
            var board = await _boardRepository.GetByIdAsync(
                command.BoardId,
                cancellationToken);

            if (board == null)
                throw new BoardNotFoundException(command.BoardId);
            var column = new Column(Guid.NewGuid(),command.BoardId, command.Title, command.CreatorId);

            board.AddColumn(column.Id, command.CreatorId);

            await _columnRepository.AddAsync(column, cancellationToken);
            _boardRepository.Update(board);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return column.Id;
        }
    }
}
