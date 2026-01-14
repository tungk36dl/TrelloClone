namespace Trello.Application.UseCases.Columns.Commands.CreateColumn
{
    public sealed class CreateColumnCommand
    {
        public Guid BoardId { get; init; }
        public string Title { get; init; } = null!;
        public Guid CreatorId { get; init; }
    }
}
