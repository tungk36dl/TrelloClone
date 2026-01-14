using Trello.Application.Dtos.Cards;
using Trello.Application.Mappings;
using Trello.Domain.Interfaces.CardRepository;

namespace Trello.Application.UseCases.Cards.Queries.GetAllCards
{
    public sealed class GetAllCardsHandler
    {
        private readonly ICardRepository _cardRepository;

        public GetAllCardsHandler(ICardRepository cardRepository)
        {
            _cardRepository = cardRepository;
        }

        public async Task<IEnumerable<CardDto>> Handle(
            GetAllCardsQuery query,
            CancellationToken cancellationToken)
        {
            var cards = await _cardRepository.GetAllAsync(cancellationToken);
            return cards.Select(CardMapper.ToDto);
        }
    }
}
