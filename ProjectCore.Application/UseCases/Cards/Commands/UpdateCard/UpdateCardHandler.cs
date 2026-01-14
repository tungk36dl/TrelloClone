using Trello.Application.Interfaces;
using Trello.Domain.Interfaces.CardRepository;

namespace Trello.Application.UseCases.Cards.Commands.UpdateCard
{
    public sealed class UpdateCardHandler
    {
        private readonly ICardRepository _cardRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCardHandler(
            ICardRepository cardRepository,
            IUnitOfWork unitOfWork)
        {
            _cardRepository = cardRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(
            UpdateCardCommand command,
            CancellationToken cancellationToken)
        {
            var card = await _cardRepository.GetByIdAsync(
                command.CardId,
                cancellationToken);

            if (card == null)
                throw new InvalidOperationException($"Card with Id {command.CardId} not found.");

            card.UpdateDetails(
                command.Title,
                command.Description,
                command.DueDate,
                command.Cover,
                command.UpdatedBy);

            _cardRepository.Update(card);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
