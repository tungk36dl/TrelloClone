using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trello.Domain.Entities
{
    public class Column
    {
        public Guid Id { get; private set; }
        public Guid BoardId { get; private set; }
        public string Title { get; private set; }

        private readonly List<Card> _cards = new();
        public IReadOnlyCollection<Card> Cards => _cards;

        protected Column() { }

        public Column(Guid id, Guid boardId, string title)
        {
            Id = id;
            BoardId = boardId;
            Title = title;
        }

        public Card AddCard(string title, Guid creatorId)
        {
            var card = new Card(Guid.NewGuid(), BoardId, Id, title, creatorId);
            _cards.Add(card);
            return card;
        }
    }

}
