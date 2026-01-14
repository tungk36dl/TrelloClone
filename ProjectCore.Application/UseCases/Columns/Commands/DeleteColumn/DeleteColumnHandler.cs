using Trello.Application.Interfaces;
using Trello.Domain.Interfaces.ColumnRepository;

namespace Trello.Application.UseCases.Columns.Commands.DeleteColumn
{
    public sealed class DeleteColumnHandler
    {
        private readonly IColumRepository _columnRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteColumnHandler(
            IColumRepository columnRepository,
            IUnitOfWork unitOfWork)
        {
            _columnRepository = columnRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(
            DeleteColumnCommand command,
            CancellationToken cancellationToken)
        {
            var column = await _columnRepository.GetColumnByIdAsync(
                command.ColumnId,
                cancellationToken);

            if (column == null)
                throw new InvalidOperationException($"Column with Id {command.ColumnId} not found.");

            _columnRepository.Remove(column);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
