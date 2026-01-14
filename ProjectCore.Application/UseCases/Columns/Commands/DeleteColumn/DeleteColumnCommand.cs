namespace Trello.Application.UseCases.Columns.Commands.DeleteColumn
{
    public sealed class DeleteColumnCommand
    {
        public Guid ColumnId { get; init; }
        public Guid DeletedBy { get; init; }
    }
}
