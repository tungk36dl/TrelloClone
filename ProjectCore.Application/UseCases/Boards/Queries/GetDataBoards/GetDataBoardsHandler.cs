using Trello.Application.Dtos.Boards;
using Trello.Application.Mappings;
using Trello.Domain.Interfaces.BoardRepository;

namespace Trello.Application.UseCases.Boards.Queries.GetDataBoards
{
    public sealed class GetDataBoardsHandler
    {
        private readonly IBoardRepository _boardRepository;

        public GetDataBoardsHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public async Task<(IEnumerable<BoardDto> Data, int TotalCount)> Handle(
            GetDataBoardsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await _boardRepository.GetDataAsync(
                query.WorkspaceId,
                query.TitleFilter,
                cancellationToken);

            var data = result.Data.Select(BoardMapper.ToDto);
            return (data, result.TotalCount);
        }
    }
}
