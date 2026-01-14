namespace Trello.Application.UseCases.Workspaces.Commands.CreateWorkspace
{
    public sealed class CreateWorkspaceCommand
    {
        public string Title { get; init; } = null!;
        public string? Description { get; init; }
        public Guid OwnerId { get; init; }
    }
}
