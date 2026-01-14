using Trello.Domain.Entities;

namespace Trello.Application.Dtos.Cards
{
    public sealed class CardDto
    {
        public Guid Id { get; set; }
        public Guid BoardId { get; set; }
        public Guid ColumnId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public IReadOnlyCollection<CardMember> Members { get; set; } = null!;
    }
}
