namespace Trello.Application.UseCases.Cards.Commands.DeleteCard
{
    public sealed class DeleteCardCommand
    {
        public Guid CardId { get; init; }
        public Guid DeletedBy { get; init; }
    }
}
