using Trello.Application.Dtos.Cards;
using Trello.Application.Mappings;
using Trello.Domain.Interfaces.CardRepository;

namespace Trello.Application.UseCases.Cards.Queries.GetCardById
{
    public sealed class GetCardByIdHandler
    {
        private readonly ICardRepository _cardRepository;

        public GetCardByIdHandler(ICardRepository cardRepository)
        {
            _cardRepository = cardRepository;
        }

        public async Task<CardDto> Handle(
            GetCardByIdQuery query,
            CancellationToken cancellationToken)
        {
            var card = await _cardRepository.GetByIdAsync(
                query.CardId,
                cancellationToken);

            if (card == null)
                throw new InvalidOperationException($"Card with Id {query.CardId} not found.");

            return CardMapper.ToDto(card);
        }
    }
}
