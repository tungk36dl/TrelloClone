namespace Trello.Application.UseCases.Workspaces.Queries.GetDataWorkspaces
{
    public sealed class GetDataWorkspacesQuery
    {
        public Guid UserId { get; init; }
        public string? TitleFilter { get; init; }
    }
}
