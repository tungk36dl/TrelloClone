using Trello.Domain.Entities;

namespace Trello.Application.Dtos.Columns
{
    public sealed class ColumnDto
    {
        public Guid Id { get; set; }
        public Guid BoardId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsArchived { get; set; }
        public DateTime LastActivityAt { get; set; }
        public IReadOnlyCollection<Card> Cards { get; set; } = null!;
    }
}
