using Trello.Application.Interfaces;
using Trello.Domain.Entities;
using Trello.Domain.Exceptions;
using Trello.Domain.Interfaces.BoardRepository;
using Trello.Domain.Interfaces.CardRepository;
using Trello.Domain.Interfaces.ColumnRepository;

namespace Trello.Application.UseCases.Cards.Commands.CreateCard
{
    public sealed class CreateCardHandler
    {
        private readonly ICardRepository _cardRepository;
        private readonly IBoardRepository _boardRepository;
        private readonly IColumnRepository _columnRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateCardHandler(
            ICardRepository cardRepository,
            IBoardRepository boardRepository,
            IColumnRepository columnRepository,
            IUnitOfWork unitOfWork)
        {
            _cardRepository = cardRepository;
            _boardRepository = boardRepository;
            _columnRepository = columnRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(
            CreateCardCommand command,
            CancellationToken cancellationToken)
        {
            // Validate board exists
            var board = await _boardRepository.GetByIdAsync(
                command.BoardId,
                cancellationToken);

            if (board == null)
                throw new BoardNotFoundException(command.BoardId);

            // Validate column exists and belongs to board
            var column = await _columnRepository.GetColumnByIdAsync(
                command.ColumnId,
                cancellationToken);

            if (column == null || column.BoardId != command.BoardId)
                throw new InvalidOperationException($"Column with Id {command.ColumnId} not found or does not belong to board.");

            var cardId = Guid.NewGuid();
            var card = new Card(
                cardId,
                command.BoardId,
                command.ColumnId,
                command.Title,
                command.CreatorId,
                command.Description);

            column.AddCard(cardId, command.CreatorId);

            await _cardRepository.AddAsync(card, cancellationToken);
            _columnRepository.Update(column);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return card.Id;
        }
    }
}
