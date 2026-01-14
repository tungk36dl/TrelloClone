using Trello.Application.Interfaces;
using Trello.Domain.Interfaces.CardRepository;

namespace Trello.Application.UseCases.Cards.Commands.DeleteCard
{
    public sealed class DeleteCardHandler
    {
        private readonly ICardRepository _cardRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCardHandler(
            ICardRepository cardRepository,
            IUnitOfWork unitOfWork)
        {
            _cardRepository = cardRepository;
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

            _cardRepository.Remove(card);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
