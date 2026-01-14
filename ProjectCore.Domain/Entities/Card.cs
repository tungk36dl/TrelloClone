using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trello.Domain.Entities
{
    public class Card : DomainEntity<Guid>
    {
        public Guid BoardId { get; private set; }
        public Guid ColumnId { get; private set; }
        public string Title { get; private set; }
        public string? Description { get; private set; }

        private readonly List<CardMember> _members = new();
        public IReadOnlyCollection<CardMember> Members => _members;

        protected Card() { }

        public Card(Guid id, Guid boardId, Guid columnId, string title, Guid createdBy, string? description = null)
            : base(id, createdBy)
        {
            BoardId = boardId;
            ColumnId = columnId;
            Title = title;
            Description = description;
        }

        public void AssignMember(Guid userId)
        {
            if (_members.Any(x => x.UserId == userId))
                return;

            _members.Add(new CardMember(Id, userId));
        }

        public void RemoveMember(Guid userId)
        {
            var member = _members.FirstOrDefault(x => x.UserId == userId);
            if (member != null)
            {
                _members.Remove(member);
            }
        }

        public void UpdateDetails(string title, string? description, Guid userId)
        {
            Title = title;
            Description = description;
            MarkUpdated(userId);
        }

        public void MoveToColumn(Guid newColumnId, Guid userId)
        {
            ColumnId = newColumnId;
            MarkUpdated(userId);
        }
    }

}
