using Microsoft.EntityFrameworkCore;
using Trello.Domain.Entities;
using Trello.Domain.Interfaces.ColumnRepository;
using Trello.Infrastructure.Persistence;

namespace Trello.Infrastructure.Repositories
{
    public sealed class ColumnRepository : IColumnRepository
    {
        private readonly ApplicationDbContext _context;

        public ColumnRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Column?> GetColumnByIdAsync(
            Guid columnId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Columns
                .FirstOrDefaultAsync(x => x.Id == columnId, cancellationToken);
        }

        public async Task AddAsync(
            Column column,
            CancellationToken cancellationToken = default)
        {
            await _context.Columns.AddAsync(column, cancellationToken);
        }

        public async Task<IEnumerable<Column>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.Columns
                .ToListAsync(cancellationToken);
        }

        public void Update(Column column)
        {
            _context.Columns.Update(column);
        }

        public void Remove(Column column)
        {
            _context.Columns.Remove(column);
        }

        public async Task<IEnumerable<Column>> GetColumnsByBoardIdAsync(
            Guid boardId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Columns
                .Where(x => x.BoardId == boardId)
                .OrderBy(x => x.UpdatedDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> ExistsAsync(
            Guid columnId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Columns.AnyAsync(x => x.Id == columnId, cancellationToken);
        }

        public async Task<(IEnumerable<Column> Data, int TotalCount)> GetDataByBoardIdAsync(
            Guid boardId,
            CancellationToken cancellationToken = default)
        {
            IQueryable<Column> query = _context.Columns
                .Where(x => x.BoardId == boardId)
                .AsNoTracking();

            var totalCount = await query.CountAsync(cancellationToken);
            var data = await query
                .OrderBy(x => x.UpdatedDate)
                .ToListAsync(cancellationToken);

            return (data, totalCount);
        }

        public async Task<(IEnumerable<Column> Data, int TotalCount)> GetDataAsync(
            CancellationToken cancellationToken = default)
        {
            IQueryable<Column> query = _context.Columns
                .AsNoTracking();

            var totalCount = await query.CountAsync(cancellationToken);
            var data = await query
                .OrderByDescending(x => x.UpdatedDate)
                .ToListAsync(cancellationToken);

            return (data, totalCount);
        }
    }
}
