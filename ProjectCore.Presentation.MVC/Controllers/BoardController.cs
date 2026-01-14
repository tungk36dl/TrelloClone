using Microsoft.AspNetCore.Mvc;
using Trello.Application.UseCases.Boards.Commands.CreateBoard;
using Trello.Application.UseCases.Boards.Commands.UpdateBoard;
using Trello.Application.UseCases.Boards.Commands.DeleteBoard;
using Trello.Application.UseCases.Boards.Queries.GetBoardById;
using Trello.Application.UseCases.Boards.Queries.GetAllBoards;
using Trello.Application.UseCases.Boards.Queries.GetDataBoards;
using Trello.Presentation.MVC.Authorization;

namespace Trello.Presentation.MVC.Controllers
{
    [Permission("BOARD", "INDEX")]
    public class BoardController : BaseController
    {
        private readonly ILogger<BoardController> _logger;
        private readonly CreateBoardHandler _createBoardHandler;
        private readonly UpdateBoardHandler _updateBoardHandler;
        private readonly DeleteBoardHandler _deleteBoardHandler;
        private readonly GetBoardByIdHandler _getBoardByIdHandler;
        private readonly GetAllBoardsHandler _getAllBoardsHandler;
        private readonly GetDataBoardsHandler _getDataBoardsHandler;

        public BoardController(
            ILogger<BoardController> logger,
            CreateBoardHandler createBoardHandler,
            UpdateBoardHandler updateBoardHandler,
            DeleteBoardHandler deleteBoardHandler,
            GetBoardByIdHandler getBoardByIdHandler,
            GetAllBoardsHandler getAllBoardsHandler,
            GetDataBoardsHandler getDataBoardsHandler)
        {
            _logger = logger;
            _createBoardHandler = createBoardHandler;
            _updateBoardHandler = updateBoardHandler;
            _deleteBoardHandler = deleteBoardHandler;
            _getBoardByIdHandler = getBoardByIdHandler;
            _getAllBoardsHandler = getAllBoardsHandler;
            _getDataBoardsHandler = getDataBoardsHandler;
        }

        public async Task<IActionResult> Index(Guid workspaceId, string? titleFilter = null)
        {
            var query = new GetDataBoardsQuery
            {
                WorkspaceId = workspaceId,
                TitleFilter = titleFilter
            };

            var result = await _getDataBoardsHandler.Handle(query, CancellationToken.None);
            ViewBag.WorkspaceId = workspaceId;
            return View(result);
        }

        [HttpGet]
        [Permission("BOARD", "CREATE")]
        public IActionResult Create(Guid workspaceId)
        {
            var command = new CreateBoardCommand
            {
                WorkspaceId = workspaceId
            };
            return View(command);
        }

        [HttpPost]
        [Permission("BOARD", "CREATE")]
        public async Task<IActionResult> Create(CreateBoardCommand command)
        {
            try
            {
                if (!CurrentUserId.HasValue)
                {
                    ModelState.AddModelError("", "Người dùng chưa đăng nhập");
                    return View(command);
                }

                command.CreatorId = CurrentUserId.Value;
                await _createBoardHandler.Handle(command, CancellationToken.None);
                return RedirectToAction(nameof(Index), new { workspaceId = command.WorkspaceId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(command);
            }
        }

        [HttpGet]
        [Permission("BOARD", "EDIT")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var board = await _getBoardByIdHandler.Handle(
                new GetBoardByIdQuery { BoardId = id },
                CancellationToken.None);

            if (board == null)
            {
                return NotFound();
            }

            var command = new UpdateBoardCommand
            {
                BoardId = board.Id,
                Title = board.Title,
                Description = board.Description,
                Visibility = board.Visibility,
                Background = board.Background
            };

            return View(command);
        }

        [HttpPost]
        [Permission("BOARD", "EDIT")]
        public async Task<IActionResult> Edit(UpdateBoardCommand command)
        {
            try
            {
                if (!CurrentUserId.HasValue)
                {
                    ModelState.AddModelError("", "Người dùng chưa đăng nhập");
                    return View(command);
                }

                command.UpdatedBy = CurrentUserId.Value;
                await _updateBoardHandler.Handle(command, CancellationToken.None);
                
                var board = await _getBoardByIdHandler.Handle(
                    new GetBoardByIdQuery { BoardId = command.BoardId },
                    CancellationToken.None);
                
                return RedirectToAction(nameof(Index), new { workspaceId = board?.WorkspaceId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(command);
            }
        }

        [HttpGet]
        [Permission("BOARD", "VIEW")]
        public async Task<IActionResult> Details(Guid id)
        {
            var board = await _getBoardByIdHandler.Handle(
                new GetBoardByIdQuery { BoardId = id },
                CancellationToken.None);

            if (board == null)
            {
                return NotFound();
            }

            return View(board);
        }

        [HttpPost]
        [Permission("BOARD", "DELETE")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var board = await _getBoardByIdHandler.Handle(
                    new GetBoardByIdQuery { BoardId = id },
                    CancellationToken.None);

                await _deleteBoardHandler.Handle(
                    new DeleteBoardCommand { BoardId = id },
                    CancellationToken.None);

                return RedirectToAction(nameof(Index), new { workspaceId = board?.WorkspaceId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting board");
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
