using Microsoft.EntityFrameworkCore;
using Trello.Domain.Entities;
using Trello.Domain.Interfaces.PermissionRepository;
using Trello.Infrastructure.Persistence;

namespace Trello.Infrastructure.Repositories
{
    public sealed class PermissionRepository : IPermissionRepository
    {
        private readonly ApplicationDbContext _context;

        public PermissionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsAsync(string module, string action, CancellationToken ct)
        {
            return await _context.Permissions
                .AnyAsync(p => p.Module == module && p.Action == action, ct);
        }

        public async Task AddAsync(Permission permission, CancellationToken ct)
        {
            await _context.Permissions.AddAsync(permission, ct);
        }

        public async Task<IEnumerable<Permission>> GetAllAsync(CancellationToken ct = default)
        {
            return await _context.Permissions.ToListAsync(ct);
        }
    }
}

