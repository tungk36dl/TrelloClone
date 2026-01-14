namespace Trello.Application.UseCases.Columns.Queries.GetDataColumns
{
    public sealed class GetDataColumnsQuery
    {
        public Guid BoardId { get; init; }
        public string? TitleFilter { get; init; }
    }
}
