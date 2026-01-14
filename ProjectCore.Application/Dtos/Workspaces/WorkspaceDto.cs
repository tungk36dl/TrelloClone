using Trello.Domain.Entities;

namespace Trello.Application.Dtos.Workspaces
{
    public sealed class WorkspaceDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public IReadOnlyCollection<WorkspaceMember> Members { get; set; } = null!;
    }
}
