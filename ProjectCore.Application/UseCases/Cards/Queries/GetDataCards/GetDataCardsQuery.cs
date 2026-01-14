namespace Trello.Application.UseCases.Cards.Queries.GetDataCards
{
    public sealed class GetDataCardsQuery
    {
        public Guid BoardId { get; init; }
        public string? TitleFilter { get; init; }
    }
}
