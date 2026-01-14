using Microsoft.EntityFrameworkCore;
using Trello.Domain.Entities;
using Trello.Domain.Interfaces.BoardRepository;
using Trello.Infrastructure.Persistence;

namespace Trello.Infrastructure.Repositories
{
    public sealed class BoardRepository : IBoardRepository
    {
        private readonly ApplicationDbContext _context;

        public BoardRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Board?> GetByIdAsync(
            Guid boardId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Boards
                .Include(x => x.Members)
                .Include(x => x.Columns)
                    .ThenInclude(c => c.Cards)
                .FirstOrDefaultAsync(x => x.Id == boardId, cancellationToken);
        }

        public async Task AddAsync(
            Board board,
            CancellationToken cancellationToken = default)
        {
            await _context.Boards.AddAsync(board, cancellationToken);
        }

        public async Task<IEnumerable<Board>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.Boards
                .Include(x => x.Members)
                .Include(x => x.Columns)
                .ToListAsync(cancellationToken);
        }

        public void Update(Board board)
        {
            _context.Boards.Update(board);
        }

        public void Remove(Board board)
        {
            _context.Boards.Remove(board);
        }

        public async Task<bool> ExistsAsync(
            Guid boardId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Boards.AnyAsync(x => x.Id == boardId, cancellationToken);
        }

        public async Task<(IEnumerable<Board> Data, int TotalCount)> GetDataAsync(
            Guid workspaceId,
            string? titleFilter,
            CancellationToken cancellationToken = default)
        {
            IQueryable<Board> query = _context.Boards
                .Include(x => x.Members)
                .Include(x => x.Columns)
                .Where(x => x.WorkspaceId == workspaceId)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(titleFilter))
            {
                query = query.Where(x => x.Title.Contains(titleFilter) || x.Slug.Contains(titleFilter));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var data = await query
                .OrderByDescending(x => x.LastActivityAt)
                .ToListAsync(cancellationToken);

            return (data, totalCount);
        }

        public async Task<(IEnumerable<Board> Data, int TotalCount)> GetDataByMemberAsync(
            Guid userId,
            string? titleFilter,
            CancellationToken cancellationToken = default)
        {
            IQueryable<Board> query = _context.Boards
                .Include(x => x.Members)
                .Include(x => x.Columns)
                .Where(x => x.Members.Any(m => m.UserId == userId))
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(titleFilter))
            {
                query = query.Where(x => x.Title.Contains(titleFilter) || x.Slug.Contains(titleFilter));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var data = await query
                .OrderByDescending(x => x.LastActivityAt)
                .ToListAsync(cancellationToken);

            return (data, totalCount);
        }

        public async Task<(IEnumerable<Board> Data, int TotalCount)> GetDataByMemberAdminAsync(
            Guid userId,
            string? titleFilter,
            CancellationToken cancellationToken = default)
        {
            IQueryable<Board> query = _context.Boards
                .Include(x => x.Members)
                .Include(x => x.Columns)
                .Where(x => x.Members.Any(m => m.UserId == userId && m.Role == Trello.Domain.Enums.BoardRole.Admin))
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(titleFilter))
            {
                query = query.Where(x => x.Title.Contains(titleFilter) || x.Slug.Contains(titleFilter));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var data = await query
                .OrderByDescending(x => x.LastActivityAt)
                .ToListAsync(cancellationToken);

            return (data, totalCount);
        }

        public async Task<(IEnumerable<Board> Data, int TotalCount)> GetDataByWorkspaceId(
            Guid workspaceId,
            CancellationToken cancellationToken = default)
        {
            IQueryable<Board> query = _context.Boards
                .Include(x => x.Members)
                .Include(x => x.Columns)
                .Where(x => x.WorkspaceId == workspaceId)
                .AsNoTracking();

            var totalCount = await query.CountAsync(cancellationToken);
            var data = await query
                .OrderByDescending(x => x.LastActivityAt)
                .ToListAsync(cancellationToken);

            return (data, totalCount);
        }
    }
}
