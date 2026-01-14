using Trello.Application.Interfaces;
using Trello.Domain.Interfaces.ColumnRepository;

namespace Trello.Application.UseCases.Columns.Commands.UpdateColumn
{
    public sealed class UpdateColumnHandler
    {
        private readonly IColumRepository _columnRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateColumnHandler(
            IColumRepository columnRepository,
            IUnitOfWork unitOfWork)
        {
            _columnRepository = columnRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(
            UpdateColumnCommand command,
            CancellationToken cancellationToken)
        {
            var column = await _columnRepository.GetColumnByIdAsync(
                command.ColumnId,
                cancellationToken);

            if (column == null)
                throw new InvalidOperationException($"Column with Id {command.ColumnId} not found.");

            column.UpdateTitle(command.Title);

            _columnRepository.Update(column);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
