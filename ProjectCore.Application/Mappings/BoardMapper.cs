using Trello.Application.Dtos.Boards;
using Trello.Domain.Entities;

namespace Trello.Application.Mappings
{
    public static class BoardMapper
    {
        public static BoardDto ToDto(Board board)
        {
            return new BoardDto
            {
                Id = board.Id,
                WorkspaceId = board.WorkspaceId,
                Title = board.Title,
                Slug = board.Slug,
                Description = board.Description,
                Visibility = board.Visibility,
                Background = board.Background,
                IsArchived = board.IsArchived,
                LastActivityAt = board.LastActivityAt,
                CreatedDate = board.CreatedDate,
                CreatedBy = board.CreatedBy,
                UpdatedDate = board.UpdatedDate,
                UpdatedBy = board.UpdatedBy,
                Columns = board.Columns,
                Members = board.Members
            };
        }
    }
}
