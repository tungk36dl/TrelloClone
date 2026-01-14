using Microsoft.AspNetCore.Mvc;
using Trello.Application.UseCases.Roles.Commands.CreateRole;
using Trello.Application.UseCases.Roles.Commands.DeleteRole;
using Trello.Application.UseCases.Roles.Commands.UpdateRole;
using Trello.Application.UseCases.Roles.Commands.AssignPermissionsToRole;
using Trello.Application.UseCases.Roles.Queries.GetAllRoles;
using Trello.Application.UseCases.Roles.Queries.GetDataRoles;
using Trello.Application.UseCases.Roles.Queries.GetRoleById;
using Trello.Application.UseCases.Permissions.Queries.GetAllPermissions;
using Trello.Domain.Interfaces.RoleRepository;
using Trello.Presentation.MVC.Authorization;
using Trello.Presentation.MVC.Models.Roles;

namespace Trello.Presentation.MVC.Controllers
{
    /// <summary>
    /// Controller quản lý roles
    /// Sử dụng PermissionAttribute để kiểm tra quyền theo luồng:
    /// HTTP Request -> Cookie Auth -> Claims -> Authorization Filter -> Query DB (UserRole, RolePermission, Permission) -> Check Permission -> Allow/403
    /// </summary>
    [Permission("ROLE", "INDEX")]
    public class RoleController : BaseController
    {
        private readonly ILogger<RoleController> _logger;
        private readonly GetAllRolesHandler _getAllRolesHandler;
        private readonly GetDataRolesHandler _getDataRolesHandler;
        private readonly CreateRoleHandler _createRoleHandler;
        private readonly UpdateRoleHandler _updateRoleHandler;
        private readonly DeleteRoleHandler _deleteRoleHandler;
        private readonly GetRoleByIdHandler _getRoleByIdHandler;
        private readonly GetAllPermissionsHandler _getAllPermissionsHandler;
        private readonly AssignPermissionsToRoleHandler _assignPermissionsToRoleHandler;

        public RoleController(
            ILogger<RoleController> logger,
            GetAllRolesHandler getAllRolesHandler,
            GetDataRolesHandler getDataRolesHandler,
            CreateRoleHandler createRoleHandler,
            UpdateRoleHandler updateRoleHandler,
            DeleteRoleHandler deleteRoleHandler,
            GetRoleByIdHandler getRoleByIdHandler,
            GetAllPermissionsHandler getAllPermissionsHandler,
            AssignPermissionsToRoleHandler assignPermissionsToRoleHandler)
        {
            _logger = logger;
            _getAllRolesHandler = getAllRolesHandler;
            _getDataRolesHandler = getDataRolesHandler;
            _createRoleHandler = createRoleHandler;
            _updateRoleHandler = updateRoleHandler;
            _deleteRoleHandler = deleteRoleHandler;
            _getRoleByIdHandler = getRoleByIdHandler;
            _getAllPermissionsHandler = getAllPermissionsHandler;
            _assignPermissionsToRoleHandler = assignPermissionsToRoleHandler;

        }

        public async Task<IActionResult> Index(
            [FromQuery] RoleQueryViewModel query)
        {
            var search = new RoleSearch
            {
                Keyword = query.Keyword,
                Name = query.Name,
                SortBy = query.SortBy,
                SortDescending = query.SortDescending,
                Page = query.Page,
                PageSize = 10
            };

            var result = await _getDataRolesHandler.Handle(search, CancellationToken.None);
            return View(result);
        }

        /// <summary>
        /// Yêu cầu quyền: ROLE.CREATE
        /// </summary>
        [HttpGet]
        [Permission("ROLE", "CREATE")]
        public async Task<IActionResult> Create()
        {
            var permissions = await _getAllPermissionsHandler.Handle(CancellationToken.None);
            ViewBag.Permissions = permissions;
            return View(new CreateRoleCommand());
        }

        /// <summary>
        /// Yêu cầu quyền: ROLE.CREATE
        /// </summary>
        [HttpPost]
        [Permission("ROLE", "CREATE")]
        public async Task<IActionResult> Create(CreateRoleCommand command)
        {
            try
            {
                if (!CurrentUserId.HasValue)
                {
                    ModelState.AddModelError("", "Người dùng chưa đăng nhập");
                    var permissions = await _getAllPermissionsHandler.Handle(CancellationToken.None);
                    ViewBag.Permissions = permissions;
                    return View(command);
                }

                command.CreatedBy = CurrentUserId.Value;
                await _createRoleHandler.Handle(command, CancellationToken.None);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                var permissions = await _getAllPermissionsHandler.Handle(CancellationToken.None);
                ViewBag.Permissions = permissions;
                return View(command);
            }
        }

        /// <summary>
        /// Yêu cầu quyền: ROLE.EDIT
        /// </summary>
        [HttpGet]
        [Permission("ROLE", "EDIT")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var role = await _getRoleByIdHandler.Handle(
                new GetRoleByIdQuery { Id = id }, 
                CancellationToken.None);
            
            if (role == null)
            {
                return NotFound();
            }
            
            // Map RoleDto to UpdateRoleCommand for the view
            var command = new UpdateRoleCommand
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description
            };

            return View(command);
        }

        /// <summary>
        /// Yêu cầu quyền: ROLE.EDIT
        /// </summary>
        [HttpPost]
        [Permission("ROLE", "EDIT")]
        public async Task<IActionResult> Edit(UpdateRoleCommand command)
        {
            try
            {
                if (!CurrentUserId.HasValue)
                {
                    ModelState.AddModelError("", "Người dùng chưa đăng nhập");
                    return View(command);
                }

                command.UpdatedBy = CurrentUserId.Value;
                await _updateRoleHandler.Handle(command, CancellationToken.None);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(command);
            }
        }

        /// <summary>
        /// Yêu cầu quyền: ROLE.DELETE
        /// </summary>
        [HttpPost]
        [Permission("ROLE", "DELETE")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _deleteRoleHandler.Handle(
                    new DeleteRoleCommand { Id = id }, 
                    CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xóa role");
            }
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Yêu cầu quyền: ROLE.EDIT (hoặc có thể tạo permission mới như ROLE.ASSIGN_PERMISSIONS)
        /// </summary>
        [HttpGet]
        [Permission("ROLE", "EDIT")]
        public async Task<IActionResult> AssignPermissions(Guid id)
        {
            var role = await _getRoleByIdHandler.Handle(
                new GetRoleByIdQuery { Id = id }, 
                CancellationToken.None);
            
            if (role == null)
            {
                return NotFound();
            }

            var permissions = await _getAllPermissionsHandler.Handle(CancellationToken.None);
            ViewBag.Permissions = permissions;
            ViewBag.Role = role;

            var command = new AssignPermissionsToRoleCommand
            {
                RoleId = role.Id,
                PermissionIds = role.PermissionIds?.ToList() ?? new List<Guid>()
            };

            return View(command);
        }

        /// <summary>
        /// Yêu cầu quyền: ROLE.EDIT
        /// </summary>
        [HttpPost]
        [Permission("ROLE", "EDIT")]
        public async Task<IActionResult> AssignPermissions(AssignPermissionsToRoleCommand command)
        {
            try
            {
                if (!CurrentUserId.HasValue)
                {
                    ModelState.AddModelError("", "Người dùng chưa đăng nhập");
                    var role = await _getRoleByIdHandler.Handle(
                        new GetRoleByIdQuery { Id = command.RoleId }, 
                        CancellationToken.None);
                    var permissions = await _getAllPermissionsHandler.Handle(CancellationToken.None);
                    ViewBag.Permissions = permissions;
                    ViewBag.Role = role;
                    return View(command);
                }

                command.UpdatedBy = CurrentUserId.Value;
                await _assignPermissionsToRoleHandler.Handle(command, CancellationToken.None);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                var role = await _getRoleByIdHandler.Handle(
                    new GetRoleByIdQuery { Id = command.RoleId }, 
                    CancellationToken.None);
                var permissions = await _getAllPermissionsHandler.Handle(CancellationToken.None);
                ViewBag.Permissions = permissions;
                ViewBag.Role = role;
                return View(command);
            }
        }
    }
}

