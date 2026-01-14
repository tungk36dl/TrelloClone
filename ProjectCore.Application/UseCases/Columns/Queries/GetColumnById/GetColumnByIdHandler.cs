using System.Text.Json;
using Trello.Application.Dtos.Cards;
using Trello.Application.Dtos.Columns;
using Trello.Application.Mappings;
using Trello.Domain.Interfaces.CardRepository;
using Trello.Domain.Interfaces.ColumnRepository;

namespace Trello.Application.UseCases.Columns.Queries.GetColumnById
{
    public sealed class GetColumnByIdHandler
    {
        private readonly IColumnRepository _columnRepository;
        private readonly ICardRepository _cardRepository;

        public GetColumnByIdHandler(
            IColumnRepository columnRepository,
            ICardRepository cardRepository)
        {
            _columnRepository = columnRepository;
            _cardRepository = cardRepository;
        }

        public async Task<ColumnDto> Handle(
            GetColumnByIdQuery query,
            CancellationToken cancellationToken)
        {
            var column = await _columnRepository.GetColumnByIdAsync(
                query.ColumnId,
                cancellationToken);

            if (column == null)
                throw new InvalidOperationException($"Column with Id {query.ColumnId} not found.");

            var columnDto = ColumnMapper.ToDto(column);

            // Load cards separately
            var cardsResult = await _cardRepository.GetDataByBoardIdAsync(
                column.BoardId,
                cancellationToken);

            var cards = cardsResult.Data
                .Where(c => c.ColumnId == column.Id && !c.IsArchived)
                .ToList();

            if (cards.Any())
            {
                var cardOrder = DeserializeOrder(column.CardOrderIds);
                var cardMap = cards.ToDictionary(c => c.Id);

                var sortedCards = cardOrder
                    .Where(cardMap.ContainsKey)
                    .Select(id => cardMap[id])
                    .ToList();

                sortedCards.AddRange(cards.Where(c => !cardOrder.Contains(c.Id)));

                columnDto.Cards = sortedCards
                    .Select(CardMapper.ToDto)
                    .ToList();
            }
            else
            {
                columnDto.Cards = new List<CardDto>();
            }

            return columnDto;
        }

        private static List<Guid> DeserializeOrder(string json)
            => JsonSerializer.Deserialize<List<Guid>>(json) ?? new();
    }
}
