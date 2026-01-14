using Trello.Application.Interfaces;
using Trello.Domain.Interfaces.CardRepository;
using Trello.Domain.Interfaces.ColumnRepository;

namespace Trello.Application.UseCases.Cards.Commands.DeleteCard
{
    public sealed class DeleteCardHandler
    {
        private readonly ICardRepository _cardRepository;
        private readonly IColumnRepository _columnRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCardHandler(
            ICardRepository cardRepository,
            IColumnRepository columnRepository,
            IUnitOfWork unitOfWork)
        {
            _cardRepository = cardRepository;
            _columnRepository = columnRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(
            DeleteCardCommand command,
            CancellationToken cancellationToken)
        {
            var card = await _cardRepository.GetByIdAsync(
                command.CardId,
                cancellationToken);

            if (card == null)
                throw new InvalidOperationException($"Card with Id {command.CardId} not found.");

            // Remove card from column's order
            var column = await _columnRepository.GetColumnByIdAsync(
                card.ColumnId,
                cancellationToken);

            if (column != null)
            {
                column.RemoveCard(card.Id, command.DeletedBy);
                _columnRepository.Update(column);
            }

            _cardRepository.Remove(card);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
