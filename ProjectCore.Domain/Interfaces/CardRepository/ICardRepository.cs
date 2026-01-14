using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trello.Domain.Entities;

namespace Trello.Domain.Interfaces.CardRepository
{
    public interface ICardRepository
    {
        Task<Card?> GetByIdAsync(Guid cardId, CancellationToken cancellationToken = default);
        Task AddAsync(Card card, CancellationToken cancellationToken = default);
        Task<IEnumerable<Card>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Guid cardId, CancellationToken cancellationToken = default);
        void Update(Card card);
        void Remove(Card card);
        Task<(IEnumerable<Card> Data, int TotalCount)> GetDataByMemberAsync(Guid userId, string? titleFilter, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Card> Data, int TotalCount)> GetDataByBoardIdAsync(Guid boardId, string? titleFilter, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Card> Data, int TotalCount)> GetDataAsync(Guid boardId, string? titleFilter, CancellationToken cancellationToken = default);
    }
}
