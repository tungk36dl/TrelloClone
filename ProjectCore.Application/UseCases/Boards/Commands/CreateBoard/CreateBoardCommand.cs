using Trello.Domain.Enums;

namespace Trello.Application.UseCases.Boards.Commands.CreateBoard
{
    public sealed class CreateBoardCommand
    {
        public Guid WorkspaceId { get; init; }
        public string Title { get; init; } = null!;
        public string? Description { get; init; }
        public Guid CreatorId { get; set; }
        public BoardVisibility Visibility { get; init; } = BoardVisibility.Private;
    }
}
