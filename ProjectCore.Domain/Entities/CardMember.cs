using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trello.Domain.Entities
{
    public class CardMember : DomainEntity<Guid>
    {
        public Guid CardId { get; private set; }
        public Guid UserId { get; private set; }

        protected CardMember() { }

        public CardMember(Guid cardId, Guid userId)
        {
            CardId = cardId;
            UserId = userId;
        }
    }

}
