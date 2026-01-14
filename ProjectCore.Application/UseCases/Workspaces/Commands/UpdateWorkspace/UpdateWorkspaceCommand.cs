namespace Trello.Application.UseCases.Workspaces.Commands.UpdateWorkspace
{
    public sealed class UpdateWorkspaceCommand
    {
        public Guid WorkspaceId { get; init; }
        public string Title { get; init; } = null!;
        public string? Description { get; init; }
        public Guid UpdatedBy { get; init; }
    }
}
