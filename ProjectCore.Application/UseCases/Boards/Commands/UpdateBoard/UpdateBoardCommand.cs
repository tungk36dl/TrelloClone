using Trello.Domain.Enums;

namespace Trello.Application.UseCases.Boards.Commands.UpdateBoard
{
    public sealed class UpdateBoardCommand
    {
        public Guid BoardId { get; init; }
        public string Title { get; init; } = null!;
        public string? Description { get; init; }
        public BoardVisibility Visibility { get; init; }
        public string? Background { get; init; }
        public Guid UpdatedBy { get; init; }
    }
}
