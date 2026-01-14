using Microsoft.EntityFrameworkCore;
using Trello.Domain.Entities;
using Trello.Domain.Interfaces.WorkspaceRepository;
using Trello.Infrastructure.Persistence;

namespace Trello.Infrastructure.Repositories
{
    public sealed class WorkspaceRepository : IWorkspaceRepository
    {
        private readonly ApplicationDbContext _context;

        public WorkspaceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Workspace?> GetByIdAsync(
            Guid workspaceId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Workspaces
                .Include(x => x.Members)
                .FirstOrDefaultAsync(x => x.Id == workspaceId, cancellationToken);
        }

        public async Task<Workspace?> GetByNameAsync(
            string name,
            CancellationToken cancellationToken = default)
        {
            return await _context.Workspaces
                .Include(x => x.Members)
                .FirstOrDefaultAsync(x => x.Title == name || x.Slug == name, cancellationToken);
        }

        public async Task<IEnumerable<Workspace>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.Workspaces
                .Include(x => x.Members)
                .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(
            Workspace workspace,
            CancellationToken cancellationToken = default)
        {
            await _context.Workspaces.AddAsync(workspace, cancellationToken);
        }

        public void Update(Workspace workspace)
        {
            _context.Workspaces.Update(workspace);
        }

        public void Remove(Workspace workspace)
        {
            _context.Workspaces.Remove(workspace);
        }

        public async Task<bool> ExistsAsync(
            Guid workspaceId,
            CancellationToken cancellationToken = default)
        {
            return await _context.Workspaces.AnyAsync(x => x.Id == workspaceId, cancellationToken);
        }

        public async Task<(IEnumerable<Workspace> Data, int TotalCount)> GetDataByMemberAsync(
            Guid userId,
            string? titleFilter,
            CancellationToken cancellationToken = default)
        {
            IQueryable<Workspace> query = _context.Workspaces
                .Include(x => x.Members)
                .Where(x => x.Members.Any(m => m.UserId == userId))
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(titleFilter))
            {
                query = query.Where(x => x.Title.Contains(titleFilter) || x.Slug.Contains(titleFilter));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var data = await query
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync(cancellationToken);

            return (data, totalCount);
        }
    }
}
