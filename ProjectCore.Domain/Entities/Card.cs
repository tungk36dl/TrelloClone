using Trello.Domain.Exceptions;

namespace Trello.Domain.Entities
{
    public class Card : DomainEntity<Guid>
    {
        public Guid BoardId { get; private set; }
        public Guid ColumnId { get; private set; }

        public string Title { get; private set; }
        public string? Description { get; private set; }

        public bool IsArchived { get; private set; }

        public DateTime? DueDate { get; private set; }
        public string? Cover { get; private set; }

        public DateTime LastActivityAt { get; private set; }

        private readonly List<CardMember> _members = new();
        public IReadOnlyCollection<CardMember> Members => _members;

        protected Card() { }

        public Card(
            Guid id,
            Guid boardId,
            Guid columnId,
            string title,
            Guid createdBy,
            string? description = null)
            : base(id, createdBy)
        {
            BoardId = boardId;
            ColumnId = columnId;
            Title = title;
            Description = description;
            LastActivityAt = DateTime.UtcNow;
        }

        // ================= Behavior =================

        public void UpdateDetails(
            string title,
            string? description,
            DateTime? dueDate,
            string? cover,
            Guid actorId)
        {
            EnsureNotArchived();

            Title = title;
            Description = description;
            DueDate = dueDate;
            Cover = cover;

            Touch(actorId);
        }

        public void MoveToColumn(Guid newColumnId, Guid actorId)
        {
            EnsureNotArchived();

            ColumnId = newColumnId;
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

        public void AssignMember(Guid targetUserId, Guid actorId)
        {
            if (_members.Any(x => x.UserId == targetUserId))
                return;

            _members.Add(new CardMember(Id, targetUserId));
            Touch(actorId);
        }

        public void RemoveMember(Guid targetUserId, Guid actorId)
        {
            var member = _members.FirstOrDefault(x => x.UserId == targetUserId);
            if (member == null) return;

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
                throw new InvalidOperationException("Card is archived");
        }
    }
}
