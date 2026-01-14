using Trello.Application.Dtos.Columns;
using Trello.Domain.Entities;
using Trello.Domain.Enums;

namespace Trello.Application.Dtos.Boards
{
    public sealed class BoardDto
    {
        public Guid Id { get; set; }
        public Guid WorkspaceId { get; set; }
        public string Title { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string? Description { get; set; }
        public BoardVisibility Visibility { get; set; }
        public string? Background { get; set; }
        public bool IsArchived { get; set; }
        public DateTime LastActivityAt { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public List<ColumnDto> Columns { get; set; } = null!;
        public IReadOnlyCollection<BoardMember> Members { get; set; } = null!;
    }
}
