using Microsoft.EntityFrameworkCore;
using Trello.Domain.Entities;
using Trello.Domain.Interfaces.CardRepository;
using Trello.Infrastructure.Persistence;

namespace Trello.Infrastructure.Repositories
{
    public sealed class CardRepository : ICardRepository
    {
        private readonly ApplicationDbContext _context;

        public CardRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Card?> GetByIdAsync(
            Guid cardId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Cards
                .Include(x => x.Members)
                .FirstOrDefaultAsync(x => x.Id == cardId, cancellationToken);
        }

        public async Task AddAsync(
            Card card,
            CancellationToken cancellationToken = default)
        {
            await _context.Cards.AddAsync(card, cancellationToken);
        }

        public async Task<IEnumerable<Card>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.Cards
                .Include(x => x.Members)
                .ToListAsync(cancellationToken);
        }

        public void Update(Card card)
        {
            _context.Cards.Update(card);
        }

        public void Remove(Card card)
        {
            _context.Cards.Remove(card);
        }

        public async Task<bool> ExistsAsync(
            Guid cardId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Cards.AnyAsync(x => x.Id == cardId, cancellationToken);
        }

        public async Task<(IEnumerable<Card> Data, int TotalCount)> GetDataByMemberAsync(
            Guid userId,
            string? titleFilter,
            CancellationToken cancellationToken = default)
        {
            IQueryable<Card> query = _context.Cards
                .Include(x => x.Members)
                .Where(x => x.Members.Any(m => m.UserId == userId))
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(titleFilter))
            {
                query = query.Where(x => x.Title.Contains(titleFilter));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var data = await query
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync(cancellationToken);

            return (data, totalCount);
        }

        public async Task<(IEnumerable<Card> Data, int TotalCount)> GetDataByBoardIdAsync(
            Guid boardId,
            string? titleFilter,
            CancellationToken cancellationToken = default)
        {
            IQueryable<Card> query = _context.Cards
                .Include(x => x.Members)
                .Where(x => x.BoardId == boardId)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(titleFilter))
            {
                query = query.Where(x => x.Title.Contains(titleFilter));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var data = await query
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync(cancellationToken);

            return (data, totalCount);
        }

        public async Task<(IEnumerable<Card> Data, int TotalCount)> GetDataAsync(
            Guid boardId,
            string? titleFilter,
            CancellationToken cancellationToken = default)
        {
            IQueryable<Card> query = _context.Cards
                .Include(x => x.Members)
                .Where(x => x.BoardId == boardId)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(titleFilter))
            {
                query = query.Where(x => x.Title.Contains(titleFilter));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var data = await query
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync(cancellationToken);

            return (data, totalCount);
        }
    }
}
