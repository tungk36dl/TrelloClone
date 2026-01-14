using Trello.Application.Dtos.Cards;
using Trello.Domain.Entities;

namespace Trello.Application.Mappings
{
    public static class CardMapper
    {
        public static CardDto ToDto(Card card)
        {
            return new CardDto
            {
                Id = card.Id,
                BoardId = card.BoardId,
                ColumnId = card.ColumnId,
                Title = card.Title,
                Description = card.Description,
                CreatedDate = card.CreatedDate,
                CreatedBy = card.CreatedBy,
                UpdatedDate = card.UpdatedDate,
                UpdatedBy = card.UpdatedBy,
                Members = card.Members
            };
        }
    }
}
