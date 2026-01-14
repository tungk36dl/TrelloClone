using Microsoft.AspNetCore.Mvc;
using Trello.Application.UseCases.Columns.Commands.CreateColumn;
using Trello.Application.UseCases.Columns.Commands.UpdateColumn;
using Trello.Application.UseCases.Columns.Commands.DeleteColumn;
using Trello.Application.UseCases.Columns.Queries.GetColumnById;
using Trello.Application.UseCases.Columns.Queries.GetAllColumns;
using Trello.Application.UseCases.Columns.Queries.GetDataColumns;
using Trello.Presentation.MVC.Authorization;

namespace Trello.Presentation.MVC.Controllers
{
    [Permission("COLUMN", "INDEX")]
    public class ColumnController : BaseController
    {
        private readonly ILogger<ColumnController> _logger;
        private readonly CreateColumnHandler _createColumnHandler;
        private readonly UpdateColumnHandler _updateColumnHandler;
        private readonly DeleteColumnHandler _deleteColumnHandler;
        private readonly GetColumnByIdHandler _getColumnByIdHandler;
        private readonly GetAllColumnsHandler _getAllColumnsHandler;
        private readonly GetDataColumnsHandler _getDataColumnsHandler;

        public ColumnController(
            ILogger<ColumnController> logger,
            CreateColumnHandler createColumnHandler,
            UpdateColumnHandler updateColumnHandler,
            DeleteColumnHandler deleteColumnHandler,
            GetColumnByIdHandler getColumnByIdHandler,
            GetAllColumnsHandler getAllColumnsHandler,
            GetDataColumnsHandler getDataColumnsHandler)
        {
            _logger = logger;
            _createColumnHandler = createColumnHandler;
            _updateColumnHandler = updateColumnHandler;
            _deleteColumnHandler = deleteColumnHandler;
            _getColumnByIdHandler = getColumnByIdHandler;
            _getAllColumnsHandler = getAllColumnsHandler;
            _getDataColumnsHandler = getDataColumnsHandler;
        }

        public async Task<IActionResult> Index(Guid boardId, string? titleFilter = null)
        {
            var query = new GetDataColumnsQuery
            {
                BoardId = boardId,
                TitleFilter = titleFilter
            };

            var result = await _getDataColumnsHandler.Handle(query, CancellationToken.None);
            ViewBag.BoardId = boardId;
            return View(result);
        }

        [HttpGet]
        [Permission("COLUMN", "CREATE")]
        public IActionResult Create(Guid boardId)
        {
            var command = new CreateColumnCommand
            {
                BoardId = boardId
            };
            return View(command);
        }

        [HttpPost]
        [Permission("COLUMN", "CREATE")]
        public async Task<IActionResult> Create(CreateColumnCommand command)
        {
            try
            {
                if (!CurrentUserId.HasValue)
                {
                    ModelState.AddModelError("", "Người dùng chưa đăng nhập");
                    return View(command);
                }

                command.CreatorId = CurrentUserId.Value;
                await _createColumnHandler.Handle(command, CancellationToken.None);
                return RedirectToAction(nameof(Index), new { boardId = command.BoardId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(command);
            }
        }

        [HttpGet]
        [Permission("COLUMN", "EDIT")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var column = await _getColumnByIdHandler.Handle(
                new GetColumnByIdQuery { ColumnId = id },
                CancellationToken.None);

            if (column == null)
            {
                return NotFound();
            }

            var command = new UpdateColumnCommand
            {
                ColumnId = column.Id,
                Title = column.Title
            };

            return View(command);
        }

        [HttpPost]
        [Permission("COLUMN", "EDIT")]
        public async Task<IActionResult> Edit(UpdateColumnCommand command)
        {
            try
            {
                await _updateColumnHandler.Handle(command, CancellationToken.None);
                
                var column = await _getColumnByIdHandler.Handle(
                    new GetColumnByIdQuery { ColumnId = command.ColumnId },
                    CancellationToken.None);
                
                return RedirectToAction(nameof(Index), new { boardId = column?.BoardId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(command);
            }
        }

        [HttpGet]
        [Permission("COLUMN", "VIEW")]
        public async Task<IActionResult> Details(Guid id)
        {
            var column = await _getColumnByIdHandler.Handle(
                new GetColumnByIdQuery { ColumnId = id },
                CancellationToken.None);

            if (column == null)
            {
                return NotFound();
            }

            return View(column);
        }

        [HttpPost]
        [Permission("COLUMN", "DELETE")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var column = await _getColumnByIdHandler.Handle(
                    new GetColumnByIdQuery { ColumnId = id },
                    CancellationToken.None);

                if (!CurrentUserId.HasValue)
                {
                    return RedirectToLogin();
                }

                await _deleteColumnHandler.Handle(
                    new DeleteColumnCommand { ColumnId = id, DeletedBy = CurrentUserId.Value },
                    CancellationToken.None);

                return RedirectToAction(nameof(Index), new { boardId = column?.BoardId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting column");
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
