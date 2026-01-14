using Trello.Application.Dtos.Columns;
using Trello.Domain.Entities;

namespace Trello.Application.Mappings
{
    public static class ColumnMapper
    {
        public static ColumnDto ToDto(Column column)
        {
            return new ColumnDto
            {
                Id = column.Id,
                BoardId = column.BoardId,
                Title = column.Title,
                Description = column.Description,
                IsArchived = column.IsArchived,
                LastActivityAt = column.LastActivityAt,
                Cards = column.Cards
            };
        }
    }
}
