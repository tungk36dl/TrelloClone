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

        // LastActivityAt là cập nhật khi có hoạt động trên bảng (thêm cột, di chuyển cột, thêm thẻ, di chuyển thẻ, v.v.)
        public DateTime LastActivityAt { get; private set; } 

        private readonly List<BoardMember> _members = new();
        public IReadOnlyCollection<BoardMember> Members => _members;

        private readonly List<Column> _columns = new();
        public IReadOnlyCollection<Column> Columns => _columns;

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

        public Column AddColumn(string title, Guid userId)
        {
            EnsureNotArchived();

            var column = new Column(Guid.NewGuid(), Id, title);

            _columns.Add(column);

            var order = GetColumnOrderIds();
            order.Add(column.Id);
            ColumnOrderIds = JsonSerializer.Serialize(order);

            Touch(userId);
            return column;
        }

        public void ReorderColumns(List<Guid> newOrder, Guid userId)
        {
            ColumnOrderIds = JsonSerializer.Serialize(newOrder);
            Touch(userId);
        }

        public void UpdateDetails(
            string title,
            string? description,
            BoardVisibility visibility,
            string? background,
            Guid userId)
        {
            Title = title;
            Slug = GenerateSlug(title);
            Description = description;
            Visibility = visibility;
            Background = background;

            Touch(userId);
        }

        public void Archive(Guid userId)
        {
            IsArchived = true;
            Touch(userId);
        }

        public void Restore(Guid userId)
        {
            IsArchived = false;
            Touch(userId);
        }

        public void AddMember(Guid userId, BoardRole role)
        {
            if (_members.Any(x => x.UserId == userId))
                return;

            _members.Add(new BoardMember(Id, userId, role));
            Touch(userId);
        }

        public void RemoveMember(Guid userId)
        {
            var member = _members.FirstOrDefault(x => x.UserId == userId);
            if (member == null) throw new NotFoundMemberException(Id, userId);

            if (member.Role == BoardRole.Admin)
                throw new AdminCannotBeRemovedException();

            _members.Remove(member);
        }

        // ================= Helper =================

        private void Touch(Guid userId)
        {
            LastActivityAt = DateTime.UtcNow;
            MarkUpdated(userId);
        }

        private void EnsureNotArchived()
        {
            if (IsArchived)
                throw new InvalidOperationException("Board is archived");
        }

        private static string GenerateSlug(string title)
            => title.ToLower().Trim().Replace(" ", "-");

        private List<Guid> GetColumnOrderIds()
            => JsonSerializer.Deserialize<List<Guid>>(ColumnOrderIds) ?? new();
    }
}
