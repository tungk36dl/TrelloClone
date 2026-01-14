using Trello.Application.Dtos.Boards;
using Trello.Application.Mappings;
using Trello.Domain.Interfaces.BoardRepository;

namespace Trello.Application.UseCases.Boards.Queries.GetAllBoards
{
    public sealed class GetAllBoardsHandler
    {
        private readonly IBoardRepository _boardRepository;

        public GetAllBoardsHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public async Task<IEnumerable<BoardDto>> Handle(
            GetAllBoardsQuery query,
            CancellationToken cancellationToken)
        {
            var boards = await _boardRepository.GetAllAsync(cancellationToken);
            return boards.Select(BoardMapper.ToDto);
        }
    }
}
