using Microsoft.EntityFrameworkCore;
using Trello.Application.Interfaces;
using Trello.Domain.ValueObjects.Permission;
using Trello.Infrastructure.Persistence;

namespace Trello.Infrastructure.Repositories
{
    public sealed class PermissionQueryRepository : IPermissionQueryRepository
    {
        private readonly ApplicationDbContext _context;

        public PermissionQueryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //public async Task<IReadOnlyList<PermissionCode>> GetPermissionsByUserIdAsync(
        //    Guid userId,
        //    CancellationToken cancellationToken)
        //{
        //    return await (
        //        from ur in _context.UserRoles
        //        join rp in _context.RolePermissions on ur.RoleId equals rp.RoleId
        //        join p in _context.Permissions on rp.PermissionId equals p.Id
        //        where ur.UserId == userId
        //        select p.Code
        //    )
        //    .Distinct()
        //    .ToListAsync(cancellationToken);
        //}

        public async Task<IReadOnlyList<PermissionCode>> GetPermissionsByUserIdAsync(
    Guid userId,
    CancellationToken cancellationToken)
        {
            return await (
                from ur in _context.UserRoles.AsNoTracking()
                join rp in _context.RolePermissions.AsNoTracking()
                    on ur.RoleId equals rp.RoleId
                join p in _context.Permissions.AsNoTracking()
                    on rp.PermissionId equals p.Id
                where ur.UserId == userId
                select p.Code
            )
            .Distinct()
            .ToListAsync(cancellationToken);
        }

    }

}
