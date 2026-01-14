namespace Trello.Application.UseCases.Columns.Commands.UpdateColumn
{
    public sealed class UpdateColumnCommand
    {
        public Guid ColumnId { get; init; }
        public string Title { get; init; } = null!;
        public Guid UpdatedBy { get; init; }
    }
}
