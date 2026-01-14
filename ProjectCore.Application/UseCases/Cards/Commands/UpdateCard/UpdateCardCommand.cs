namespace Trello.Application.UseCases.Cards.Commands.UpdateCard
{
    public sealed class UpdateCardCommand
    {
        public Guid CardId { get; init; }
        public string Title { get; init; } = null!;
        public string? Description { get; init; }
        public Guid UpdatedBy { get; init; }
    }
}
