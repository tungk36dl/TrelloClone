using Trello.Application.Interfaces;
using Trello.Domain.Interfaces.CardRepository;
using Trello.Domain.Interfaces.ColumnRepository;

namespace Trello.Application.UseCases.Cards.Commands.MoveCard
{
    public sealed class MoveCardHandler
    {
        private readonly ICardRepository _cardRepository;
        private readonly IColumnRepository _columnRepository;
        private readonly IUnitOfWork _unitOfWork;

        public MoveCardHandler(
            ICardRepository cardRepository,
            IColumnRepository columnRepository,
            IUnitOfWork unitOfWork)
        {
            _cardRepository = cardRepository;
            _columnRepository = columnRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(
            MoveCardCommand command,
            CancellationToken cancellationToken)
        {
            var card = await _cardRepository.GetByIdAsync(
                command.CardId,
                cancellationToken);

            if (card == null)
                throw new InvalidOperationException($"Card with Id {command.CardId} not found.");

            // Validate new column exists and belongs to same board
            var newColumn = await _columnRepository.GetColumnByIdAsync(
                command.NewColumnId,
                cancellationToken);

            if (newColumn == null || newColumn.BoardId != card.BoardId)
                throw new InvalidOperationException($"Column with Id {command.NewColumnId} not found or does not belong to the same board.");

            // Get old column to remove card from its order
            var oldColumn = await _columnRepository.GetColumnByIdAsync(
                card.ColumnId,
                cancellationToken);

            if (oldColumn != null)
            {
                oldColumn.RemoveCard(card.Id, command.UpdatedBy);
                _columnRepository.Update(oldColumn);
            }

            // Add card to new column's order
            newColumn.AddCard(card.Id, command.UpdatedBy);
            _columnRepository.Update(newColumn);

            // Move card to new column
            card.MoveToColumn(command.NewColumnId, command.UpdatedBy);

            _cardRepository.Update(card);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
