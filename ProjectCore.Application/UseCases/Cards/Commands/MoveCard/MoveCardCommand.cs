namespace Trello.Application.UseCases.Cards.Commands.MoveCard
{
    public sealed class MoveCardCommand
    {
        public Guid CardId { get; init; }
        public Guid NewColumnId { get; init; }
        public Guid UpdatedBy { get; init; }
    }
}
