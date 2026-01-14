using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trello.Domain.Entities;

namespace Trello.Domain.Interfaces.ColumnRepository
{
    public interface IColumRepository
    {
        Task<Column?> GetColumnByIdAsync(Guid columnId, CancellationToken cancellationToken = default);
        Task AddAsync(Column column, CancellationToken cancellationToken = default);
        Task<IEnumerable<Column>> GetAllAsync(CancellationToken cancellationToken = default);
        void Update(Column column);
        void Remove(Column column);
        Task<IEnumerable<Column>> GetColumnsByBoardIdAsync(Guid boardId, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Guid columnId, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Column> Data, int TotalCount)> GetDataByBoardIdAsync(Guid boardId, string? titleFilter, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Column> Data, int TotalCount)> GetDataAsync(CancellationToken cancellationToken = default);
    }
}
