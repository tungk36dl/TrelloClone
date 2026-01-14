using Trello.Application.Dtos.Columns;
using Trello.Application.Mappings;
using Trello.Domain.Interfaces.ColumnRepository;

namespace Trello.Application.UseCases.Columns.Queries.GetAllColumns
{
    public sealed class GetAllColumnsHandler
    {
        private readonly IColumnRepository _columnRepository;

        public GetAllColumnsHandler(IColumnRepository columnRepository)
        {
            _columnRepository = columnRepository;
        }

        public async Task<IEnumerable<ColumnDto>> Handle(
            GetAllColumnsQuery query,
            CancellationToken cancellationToken)
        {
            var columns = await _columnRepository.GetAllAsync(cancellationToken);
            return columns.Select(ColumnMapper.ToDto);
        }
    }
}
