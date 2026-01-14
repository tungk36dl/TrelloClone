using Microsoft.AspNetCore.Mvc;
using Trello.Application.UseCases.Workspaces.Commands.CreateWorkspace;
using Trello.Application.UseCases.Workspaces.Commands.UpdateWorkspace;
using Trello.Application.UseCases.Workspaces.Commands.DeleteWorkspace;
using Trello.Application.UseCases.Workspaces.Queries.GetWorkspaceById;
using Trello.Application.UseCases.Workspaces.Queries.GetAllWorkspaces;
using Trello.Application.UseCases.Workspaces.Queries.GetDataWorkspaces;
using Trello.Presentation.MVC.Authorization;

namespace Trello.Presentation.MVC.Controllers
{
    [Permission("WORKSPACE", "INDEX")]
    public class WorkspaceController : BaseController
    {
        private readonly ILogger<WorkspaceController> _logger;
        private readonly CreateWorkspaceHandler _createWorkspaceHandler;
        private readonly UpdateWorkspaceHandler _updateWorkspaceHandler;
        private readonly DeleteWorkspaceHandler _deleteWorkspaceHandler;
        private readonly GetWorkspaceByIdHandler _getWorkspaceByIdHandler;
        private readonly GetAllWorkspacesHandler _getAllWorkspacesHandler;
        private readonly GetDataWorkspacesHandler _getDataWorkspacesHandler;

        public WorkspaceController(
            ILogger<WorkspaceController> logger,
            CreateWorkspaceHandler createWorkspaceHandler,
            UpdateWorkspaceHandler updateWorkspaceHandler,
            DeleteWorkspaceHandler deleteWorkspaceHandler,
            GetWorkspaceByIdHandler getWorkspaceByIdHandler,
            GetAllWorkspacesHandler getAllWorkspacesHandler,
            GetDataWorkspacesHandler getDataWorkspacesHandler)
        {
            _logger = logger;
            _createWorkspaceHandler = createWorkspaceHandler;
            _updateWorkspaceHandler = updateWorkspaceHandler;
            _deleteWorkspaceHandler = deleteWorkspaceHandler;
            _getWorkspaceByIdHandler = getWorkspaceByIdHandler;
            _getAllWorkspacesHandler = getAllWorkspacesHandler;
            _getDataWorkspacesHandler = getDataWorkspacesHandler;
        }

        public async Task<IActionResult> Index(string? titleFilter = null)
        {
            if (!CurrentUserId.HasValue)
            {
                return RedirectToLogin();
            }

            var query = new GetDataWorkspacesQuery
            {
                UserId = CurrentUserId.Value,
                TitleFilter = titleFilter
            };

            var result = await _getDataWorkspacesHandler.Handle(query, CancellationToken.None);
            return View(result);
        }

        [HttpGet]
        [Permission("WORKSPACE", "CREATE")]
        public IActionResult Create()
        {
            return View(new CreateWorkspaceCommand());
        }

        [HttpPost]
        [Permission("WORKSPACE", "CREATE")]
        public async Task<IActionResult> Create(CreateWorkspaceCommand command)
        {
            try
            {
                if (!CurrentUserId.HasValue)
                {
                    ModelState.AddModelError("", "Người dùng chưa đăng nhập");
                    return View(command);
                }

                command.OwnerId = CurrentUserId.Value;
                await _createWorkspaceHandler.Handle(command, CancellationToken.None);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(command);
            }
        }

        [HttpGet]
        [Permission("WORKSPACE", "EDIT")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var workspace = await _getWorkspaceByIdHandler.Handle(
                new GetWorkspaceByIdQuery { WorkspaceId = id },
                CancellationToken.None);

            if (workspace == null)
            {
                return NotFound();
            }

            var command = new UpdateWorkspaceCommand
            {
                WorkspaceId = workspace.Id,
                Title = workspace.Title,
                Description = workspace.Description
            };

            return View(command);
        }

        [HttpPost]
        [Permission("WORKSPACE", "EDIT")]
        public async Task<IActionResult> Edit(UpdateWorkspaceCommand command)
        {
            try
            {
                if (!CurrentUserId.HasValue)
                {
                    ModelState.AddModelError("", "Người dùng chưa đăng nhập");
                    return View(command);
                }

                command.UpdatedBy = CurrentUserId.Value;
                await _updateWorkspaceHandler.Handle(command, CancellationToken.None);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(command);
            }
        }

        [HttpGet]
        [Permission("WORKSPACE", "VIEW")]
        public async Task<IActionResult> Details(Guid id)
        {
            var workspace = await _getWorkspaceByIdHandler.Handle(
                new GetWorkspaceByIdQuery { WorkspaceId = id },
                CancellationToken.None);

            if (workspace == null)
            {
                return NotFound();
            }

            return View(workspace);
        }

        [HttpPost]
        [Permission("WORKSPACE", "DELETE")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _deleteWorkspaceHandler.Handle(
                    new DeleteWorkspaceCommand { WorkspaceId = id },
                    CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting workspace");
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
