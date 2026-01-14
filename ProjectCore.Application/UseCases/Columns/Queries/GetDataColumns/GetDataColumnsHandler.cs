using Trello.Application.Dtos.Columns;
using Trello.Application.Mappings;
using Trello.Domain.Interfaces.ColumnRepository;

namespace Trello.Application.UseCases.Columns.Queries.GetDataColumns
{
    public sealed class GetDataColumnsHandler
    {
        private readonly IColumRepository _columnRepository;

        public GetDataColumnsHandler(IColumRepository columnRepository)
        {
            _columnRepository = columnRepository;
        }

        public async Task<(IEnumerable<ColumnDto> Data, int TotalCount)> Handle(
            GetDataColumnsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await _columnRepository.GetDataByBoardIdAsync(
                query.BoardId,
                query.TitleFilter,
                cancellationToken);

            var data = result.Data.Select(ColumnMapper.ToDto);
            return (data, result.TotalCount);
        }
    }
}
