using Trello.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trello.Domain.Entities
{
    public class BoardMember : DomainEntity<Guid>
    {
        public Guid BoardId { get; private set; }
        public Guid UserId { get; private set; }
        public BoardRole Role { get; private set; }

        protected BoardMember() { }

        public BoardMember(Guid boardId, Guid userId, BoardRole role)
        {
            BoardId = boardId;
            UserId = userId;
            Role = role;
        }

        public void ChangeRole(BoardRole role)
        {
            Role = role;
        }
    }

}
