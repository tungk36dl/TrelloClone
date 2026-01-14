namespace Trello.Application.UseCases.Cards.Commands.CreateCard
{
    public sealed class CreateCardCommand
    {
        public Guid BoardId { get; init; }
        public Guid ColumnId { get; init; }
        public string Title { get; init; } = null!;
        public string? Description { get; init; }
        public Guid CreatorId { get; init; }
    }
}
