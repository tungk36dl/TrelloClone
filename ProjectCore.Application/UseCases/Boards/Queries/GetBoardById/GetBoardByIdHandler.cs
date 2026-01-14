using Trello.Application.Dtos.Boards;
using Trello.Application.Mappings;
using Trello.Domain.Exceptions;
using Trello.Domain.Interfaces.BoardRepository;

namespace Trello.Application.UseCases.Boards.Queries.GetBoardById
{
    public sealed class GetBoardByIdHandler
    {
        private readonly IBoardRepository _boardRepository;

        public GetBoardByIdHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public async Task<BoardDto> Handle(
            GetBoardByIdQuery query,
            CancellationToken cancellationToken)
        {
            var board = await _boardRepository.GetByIdAsync(
                query.BoardId,
                cancellationToken);

            if (board == null)
                throw new BoardNotFoundException(query.BoardId);

            return BoardMapper.ToDto(board);
        }
    }
}
