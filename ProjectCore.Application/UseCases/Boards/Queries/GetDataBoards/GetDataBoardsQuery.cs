namespace Trello.Application.UseCases.Boards.Queries.GetDataBoards
{
    public sealed class GetDataBoardsQuery
    {
        public Guid WorkspaceId { get; init; }
        public string? TitleFilter { get; init; }
    }
}
