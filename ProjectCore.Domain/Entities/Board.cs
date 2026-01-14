using System.Text.Json;
using Trello.Domain.Enums;
using Trello.Domain.Exceptions;

namespace Trello.Domain.Entities
{
    public class Board : DomainEntity<Guid>
    {
        public Guid WorkspaceId { get; private set; }

        public string Title { get; private set; }
        public string Slug { get; private set; }
        public string? Description { get; private set; }

        public BoardVisibility Visibility { get; private set; }

        /// <summary>
        /// JSON array of ColumnIds
        /// </summary>
        public string ColumnOrderIds { get; private set; } = "[]";

        public string? Background { get; private set; }

        public bool IsArchived { get; private set; }

        public DateTime LastActivityAt { get; private set; }

        private readonly List<BoardMember> _members = new();
        public IReadOnlyCollection<BoardMember> Members => _members;

        protected Board() { }

        public Board(
            Guid id,
            Guid workspaceId,
            string title,
            Guid creatorId,
            BoardVisibility visibility = BoardVisibility.Private)
            : base(id, creatorId)
        {
            WorkspaceId = workspaceId;
            Title = title;
            Slug = GenerateSlug(title);
            Visibility = visibility;
            LastActivityAt = DateTime.UtcNow;

            _members.Add(new BoardMember(id, creatorId, BoardRole.Admin));
        }

        // ================= Behavior =================

        public void AddColumn(Guid columnId, Guid actorId)
        {
            EnsureNotArchived();

            var order = GetColumnOrderIds();
            order.Add(columnId);

            ColumnOrderIds = JsonSerializer.Serialize(order);
            Touch(actorId);
        }

        public void RemoveColumn(Guid columnId, Guid actorId)
        {
            var order = GetColumnOrderIds();
            order.Remove(columnId);

            ColumnOrderIds = JsonSerializer.Serialize(order);
            Touch(actorId);
        }

        public void ReorderColumns(List<Guid> newOrder, Guid actorId)
        {
            ColumnOrderIds = JsonSerializer.Serialize(newOrder);
            Touch(actorId);
        }

        public void UpdateDetails(
            string title,
            string? description,
            BoardVisibility visibility,
            string? background,
            Guid actorId)
        {
            Title = title;
            Slug = GenerateSlug(title);
            Description = description;
            Visibility = visibility;
            Background = background;

            Touch(actorId);
        }

        public void Archive(Guid actorId)
        {
            IsArchived = true;
            Touch(actorId);
        }

        public void Restore(Guid actorId)
        {
            IsArchived = false;
            Touch(actorId);
        }

        public void AddMember(Guid targetUserId, BoardRole role, Guid actorId)
        {
            EnsureAdmin(actorId);

            if (_members.Any(x => x.UserId == targetUserId))
                return;

            _members.Add(new BoardMember(Id, targetUserId, role));
            Touch(actorId);
        }

        public void RemoveMember(Guid targetUserId, Guid actorId)
        {
            EnsureAdmin(actorId);

            var member = _members.FirstOrDefault(x => x.UserId == targetUserId)
                ?? throw new NotFoundMemberException(Id, targetUserId);

            if (member.Role == BoardRole.Admin)
                throw new AdminCannotBeRemovedException();

            _members.Remove(member);
            Touch(actorId);
        }

        // ================= Helper =================

        private void Touch(Guid actorId)
        {
            LastActivityAt = DateTime.UtcNow;
            MarkUpdated(actorId);
        }

        private void EnsureNotArchived()
        {
            if (IsArchived)
                throw new InvalidOperationException("Board is archived");
        }

        private void EnsureAdmin(Guid userId)
        {
            var member = _members.FirstOrDefault(x => x.UserId == userId);
            if (member?.Role != BoardRole.Admin)
                throw new UnauthorizedAccessException("Admin permission required");
        }

        private static string GenerateSlug(string title)
            => title.ToLower().Trim().Replace(" ", "-");

        private List<Guid> GetColumnOrderIds()
            => JsonSerializer.Deserialize<List<Guid>>(ColumnOrderIds) ?? new();
    }
}
