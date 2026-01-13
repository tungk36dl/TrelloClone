using Trello.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trello.Domain.Entities
{
    public class Board : DomainEntity<Guid>
    {
        public Guid WorkspaceId { get; private set; }
        public string Title { get; private set; }
        public string Slug { get; private set; }

        private readonly List<BoardMember> _members = new();
        public IReadOnlyCollection<BoardMember> Members => _members;

        private readonly List<Column> _columns = new();
        public IReadOnlyCollection<Column> Columns => _columns;

        protected Board() { }

        public Board(Guid id, Guid workspaceId, string title, Guid creatorId)
            : base(id, creatorId)
        {
            WorkspaceId = workspaceId;
            Title = title;
            Slug = title.ToLower().Replace(" ", "-");

            _members.Add(new BoardMember(id, creatorId, Enums.BoardRole.Admin));
        }

        public void AddMember(Guid userId, BoardRole role)
        {
            if (_members.Any(x => x.UserId == userId))
                return;

            _members.Add(new BoardMember(Id, userId, role));
        }

        public Column AddColumn(string title, Guid userId)
        {
            var column = new Column(Guid.NewGuid(), Id, title);
            _columns.Add(column);
            return column;
        }
    }

}
