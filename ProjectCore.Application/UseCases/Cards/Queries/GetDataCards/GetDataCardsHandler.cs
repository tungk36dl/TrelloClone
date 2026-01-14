using Trello.Application.Dtos.Cards;
using Trello.Application.Mappings;
using Trello.Domain.Interfaces.CardRepository;

namespace Trello.Application.UseCases.Cards.Queries.GetDataCards
{
    public sealed class GetDataCardsHandler
    {
        private readonly ICardRepository _cardRepository;

        public GetDataCardsHandler(ICardRepository cardRepository)
        {
            _cardRepository = cardRepository;
        }

        public async Task<(IEnumerable<CardDto> Data, int TotalCount)> Handle(
            GetDataCardsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await _cardRepository.GetDataAsync(
                query.BoardId,
                query.TitleFilter,
                cancellationToken);

            var data = result.Data.Select(CardMapper.ToDto);
            return (data, result.TotalCount);
        }
    }
}
