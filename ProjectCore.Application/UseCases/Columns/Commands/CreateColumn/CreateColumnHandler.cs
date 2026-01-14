using Trello.Application.Interfaces;
using Trello.Domain.Exceptions;
using Trello.Domain.Interfaces.BoardRepository;
using Trello.Domain.Interfaces.ColumnRepository;

namespace Trello.Application.UseCases.Columns.Commands.CreateColumn
{
    public sealed class CreateColumnHandler
    {
        private readonly IBoardRepository _boardRepository;
        private readonly IColumRepository _columnRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateColumnHandler(
            IBoardRepository boardRepository,
            IColumRepository columnRepository,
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

            var column = board.AddColumn(command.Title, command.CreatorId);

            await _columnRepository.AddAsync(column, cancellationToken);
            _boardRepository.Update(board);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return column.Id;
        }
    }
}
