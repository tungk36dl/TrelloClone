using System.Text.Json;

namespace Trello.Domain.Entities
{
    public class Column
    {
        public Guid Id { get; private set; }
        public Guid BoardId { get; private set; }

        public string Title { get; private set; }
        public string? Description { get; private set; }

        /// <summary>
        /// JSON array of CardIds
        /// </summary>
        public string CardOrderIds { get; private set; } = "[]";

        // Có thể lưu trữ cột 
        public bool IsArchived { get; private set; }

        public DateTime LastActivityAt { get; private set; }

        private readonly List<Card> _cards = new();
        public IReadOnlyCollection<Card> Cards => _cards;

        protected Column() { }

        public Column(Guid id, Guid boardId, string title)
        {
            Id = id;
            BoardId = boardId;
            Title = title;
            LastActivityAt = DateTime.UtcNow;
        }

        // ================= Behavior =================

        public Card AddCard(string title, Guid creatorId, string? description = null)
        {
            EnsureNotArchived();

            var card = new Card(Guid.NewGuid(), BoardId, Id, title, creatorId, description);

            _cards.Add(card);

            var order = GetCardOrderIds();
            order.Add(card.Id);
            CardOrderIds = JsonSerializer.Serialize(order);

            Touch();
            return card;
        }

        public void ReorderCards(List<Guid> newOrder)
        {
            CardOrderIds = JsonSerializer.Serialize(newOrder);
            Touch();
        }

        public void Archive()
        {
            IsArchived = true;
            Touch();
        }

        public void Restore()
        {
            IsArchived = false;
            Touch();
        }

        public void UpdateTitle(string title)
        {
            Title = title;
            Touch();
        }

        // ================= Helper =================

        private List<Guid> GetCardOrderIds()
        {
            return JsonSerializer.Deserialize<List<Guid>>(CardOrderIds)
                   ?? new List<Guid>();
        }

        private void Touch()
        {
            LastActivityAt = DateTime.UtcNow;
        }

        private void EnsureNotArchived()
        {
            if (IsArchived)
                throw new InvalidOperationException("Column is archived");
        }
    }
}
