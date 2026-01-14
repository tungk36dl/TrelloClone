using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trello.Domain.Entities;

namespace Trello.Domain.Interfaces.BoardRepository
{
    public interface IBoardRepository
    {
        Task<Board?> GetByIdAsync(Guid boardId, CancellationToken cancellationToken = default);
        Task AddAsync(Board board, CancellationToken cancellationToken = default);
        Task<IEnumerable<Board>> GetAllAsync(CancellationToken cancellationToken = default);
        void Update(Board board);
        void Remove(Board board);

        Task<(IEnumerable<Board> Data, int TotalCount)> GetDataAsync(Guid workspaceId, string? titleFilter, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Guid boardId, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Board> Data, int TotalCount)> GetDataByMemberAsync(Guid userId, string? titleFilter, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Board> Data, int TotalCount)> GetDataByMemberAdminAsync(Guid userId,  string? titleFilter, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Board> Data, int TotalCount)> GetDataByWorkspaceId(Guid workspaceId, CancellationToken cancellationToken = default);
    }
}
