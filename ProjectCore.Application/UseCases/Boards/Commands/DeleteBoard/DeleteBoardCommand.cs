namespace Trello.Application.UseCases.Boards.Commands.DeleteBoard
{
    public sealed class DeleteBoardCommand
    {
        public Guid BoardId { get; init; }
    }
}
