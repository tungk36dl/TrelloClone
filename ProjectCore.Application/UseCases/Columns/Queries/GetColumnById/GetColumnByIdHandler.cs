using Trello.Application.Dtos.Columns;
using Trello.Application.Mappings;
using Trello.Domain.Interfaces.ColumnRepository;

namespace Trello.Application.UseCases.Columns.Queries.GetColumnById
{
    public sealed class GetColumnByIdHandler
    {
        private readonly IColumRepository _columnRepository;

        public GetColumnByIdHandler(IColumRepository columnRepository)
        {
            _columnRepository = columnRepository;
        }

        public async Task<ColumnDto> Handle(
            GetColumnByIdQuery query,
            CancellationToken cancellationToken)
        {
            var column = await _columnRepository.GetColumnByIdAsync(
                query.ColumnId,
                cancellationToken);

            if (column == null)
                throw new InvalidOperationException($"Column with Id {query.ColumnId} not found.");

            return ColumnMapper.ToDto(column);
        }
    }
}
