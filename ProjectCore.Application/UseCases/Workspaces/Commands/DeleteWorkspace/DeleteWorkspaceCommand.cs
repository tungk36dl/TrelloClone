namespace Trello.Application.UseCases.Workspaces.Commands.DeleteWorkspace
{
    public sealed class DeleteWorkspaceCommand
    {
        public Guid WorkspaceId { get; init; }
    }
}
