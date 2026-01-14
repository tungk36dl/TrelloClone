using System.Text.Json;

namespace Trello.Domain.Entities
{
    public class Column : DomainEntity<Guid>
    {
        public Guid BoardId { get; private set; }

        public string Title { get; private set; }
        public string? Description { get; private set; }

        /// <summary>
        /// JSON array of CardIds
        /// </summary>
        public string CardOrderIds { get; private set; } = "[]";

        public bool IsArchived { get; private set; }

        protected Column() { }

        public Column(Guid id, Guid boardId, string title, Guid createdBy)
            : base(id, createdBy)
        {
            BoardId = boardId;
            Title = title;
        }

        // ================= Behavior =================

        public void AddCard(Guid cardId, Guid updatedBy)
        {
            EnsureNotArchived();

            var order = GetCardOrderIds();
            order.Add(cardId);

            CardOrderIds = JsonSerializer.Serialize(order);
            MarkUpdated(updatedBy);
        }

        public void AddCard(string title, Guid cardId, Guid updatedBy)
        {
            EnsureNotArchived();
            var order = GetCardOrderIds();
            order.Add(cardId);
            CardOrderIds = JsonSerializer.Serialize(order);
            MarkUpdated(updatedBy);
        }

        public void RemoveCard(Guid cardId, Guid updatedBy)
        {
            var order = GetCardOrderIds();
            order.Remove(cardId);

            CardOrderIds = JsonSerializer.Serialize(order);
            MarkUpdated(updatedBy);
        }

        public void ReorderCards(List<Guid> newOrder, Guid updatedBy)
        {
            CardOrderIds = JsonSerializer.Serialize(newOrder);
            MarkUpdated(updatedBy);
        }

        public void Rename(string title, Guid updatedBy)
        {
            Title = title;
            MarkUpdated(updatedBy);
        }

        public void Archive(Guid updatedBy)
        {
            IsArchived = true;
            MarkUpdated(updatedBy);
        }

        public void Restore(Guid updatedBy)
        {
            IsArchived = false;
            MarkUpdated(updatedBy);
        }

        // ================= Helper =================

        private List<Guid> GetCardOrderIds()
        {
            return JsonSerializer.Deserialize<List<Guid>>(CardOrderIds)
                   ?? new List<Guid>();
        }

        private void EnsureNotArchived()
        {
            if (IsArchived)
                throw new InvalidOperationException("Column is archived");
        }

        public void UpdateTitle(string title)
        {
            throw new NotImplementedException();
        }
    }
}
