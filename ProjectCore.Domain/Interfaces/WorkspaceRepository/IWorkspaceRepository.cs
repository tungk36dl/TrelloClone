using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trello.Domain.Entities;

namespace Trello.Domain.Interfaces.WorkspaceRepository
{
    public interface IWorkspaceRepository
    {
        Task<Workspace?> GetByIdAsync(Guid workspaceId, CancellationToken cancellationToken = default);
        Task<Workspace?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<IEnumerable<Workspace>> GetAllAsync(CancellationToken cancellationToken = default);
        Task AddAsync(Workspace workspace, CancellationToken cancellationToken = default);
        void Update(Workspace workspace);
        void Remove(Workspace workspace);
        Task<bool> ExistsAsync(Guid workspaceId, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Workspace> Data, int TotalCount)> GetDataByMemberAsync(Guid userId, string? titleFilter, CancellationToken cancellationToken = default);
    }
}
