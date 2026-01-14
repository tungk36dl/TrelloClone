using System.Text.Json;
using Trello.Application.Dtos.Boards;
using Trello.Application.Dtos.Cards;
using Trello.Application.Dtos.Columns;
using Trello.Application.Mappings;
using Trello.Domain.Exceptions;
using Trello.Domain.Interfaces.BoardRepository;
using Trello.Domain.Interfaces.CardRepository;
using Trello.Domain.Interfaces.ColumnRepository;

namespace Trello.Application.UseCases.Boards.Queries.GetBoardById
{
    public sealed class GetBoardByIdHandler
    {
        private readonly IBoardRepository _boardRepository;
        private readonly IColumnRepository _columnRepository;
        private readonly ICardRepository _cardRepository;

        public GetBoardByIdHandler(IBoardRepository boardRepository, IColumnRepository columnRepository, ICardRepository cardRepository)
        {
            _boardRepository = boardRepository;
            _columnRepository = columnRepository;
            _cardRepository = cardRepository;
        }

        public async Task<BoardDto> Handle(
    GetBoardByIdQuery query,
    CancellationToken cancellationToken)
        {
            var board = await _boardRepository.GetByIdAsync(query.BoardId, cancellationToken)
                ?? throw new BoardNotFoundException(query.BoardId);

            var boardDto = BoardMapper.ToDto(board);

            var columnOrder = DeserializeOrder(board.ColumnOrderIds);

            var columnsResult = await _columnRepository
                .GetDataByBoardIdAsync(board.Id, cancellationToken);

            var columns = columnsResult.Data
                .Where(c => !c.IsArchived)
                .ToList();

            if (!columns.Any())
            {
                boardDto.Columns = new List<ColumnDto>();
                return boardDto;
            }

            var columnMap = columns.ToDictionary(c => c.Id);

            var sortedColumns = columnOrder
                .Where(columnMap.ContainsKey)
                .Select(id => columnMap[id])
                .ToList();

            sortedColumns.AddRange(columns.Where(c => !columnOrder.Contains(c.Id)));

            //var columnIds = sortedColumns.Select(c => c.Id).ToList();

            var cardsResult = await _cardRepository
                .GetDataByBoardIdAsync(board.Id, cancellationToken);

            var cards = cardsResult.Data
                .Where(c => !c.IsArchived)
                .ToList();

            var cardsByColumn = cards.GroupBy(c => c.ColumnId)
                                     .ToDictionary(g => g.Key, g => g.ToList());

            boardDto.Columns = sortedColumns.Select(column =>
            {
                var columnDto = ColumnMapper.ToDto(column);

                if (!cardsByColumn.TryGetValue(column.Id, out var columnCards))
                {
                    columnDto.Cards = new List<CardDto>();
                    return columnDto;
                }

                var cardOrder = DeserializeOrder(column.CardOrderIds);

                var cardMap = columnCards.ToDictionary(c => c.Id);

                var sortedCards = cardOrder
                    .Where(cardMap.ContainsKey)
                    .Select(id => cardMap[id])
                    .ToList();

                sortedCards.AddRange(columnCards.Where(c => !cardOrder.Contains(c.Id)));

                columnDto.Cards = sortedCards
                    .Select(CardMapper.ToDto)
                    .ToList();

                return columnDto;
            }).ToList();

            return boardDto;
        }

        private static List<Guid> DeserializeOrder(string json)
            => JsonSerializer.Deserialize<List<Guid>>(json) ?? new();

    }
}
