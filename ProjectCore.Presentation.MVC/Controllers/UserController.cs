using Microsoft.AspNetCore.Mvc;
using Trello.Application.Common.Security;
using Trello.Application.UseCases.Users.Commands.CreateUser;
using Trello.Application.UseCases.Users.Commands.DeleteUser;
using Trello.Application.UseCases.Users.Commands.UpdateUser;
using Trello.Application.UseCases.Users.Queries.GetAllUsers;
using Trello.Application.UseCases.Users.Queries.GetDataUsers;
using Trello.Application.UseCases.Roles.Queries.GetAllRoles;
using Trello.Application.UseCases.Users.Queries.GetUserById;
using Trello.Domain.Interfaces.UserRepository;
using Trello.Presentation.MVC.Authorization;
using Trello.Presentation.MVC.Models.Users;
using Trello.Application.UseCases.Users.Commands.UpdateAccount;

namespace Trello.Presentation.MVC.Controllers
{
    /// <summary>
    /// Controller quản lý users
    /// Sử dụng PermissionAttribute để kiểm tra quyền theo luồng:
    /// HTTP Request -> Cookie Auth -> Claims -> Authorization Filter -> Query DB (UserRole, RolePermission, Permission) -> Check Permission -> Allow/403
    /// </summary>
    [Permission("USER", "INDEX")]
    public class UserController : BaseController
    {
        private readonly ILogger<UserController> _logger;
        private readonly IPasswordHasher _passwordHasher;


        private readonly GetAllUsersHandler _getAllUsersHandler;
        private readonly GetDataUserHandler _getDataUserHandler;
        private readonly GetAllRolesHandler _getAllRolesHandler;
        private readonly CreateUserHandler _createUserHandler;
        private readonly UpdateUserHandler _updateUserHandler;
        private readonly DeleteUserHandler _deleteUserHandler;
        private readonly GetUserByIdHandler _getUserByIdHandler;
        private readonly UpdateAccountHandler _updateAccountHandler;
        public UserController(
            ILogger<UserController> logger,
            IPasswordHasher passwordHasher,
            GetAllUsersHandler getAllUsersHandler,
            GetDataUserHandler getDataUserHandler,
            GetAllRolesHandler getAllRolesHandler,
            CreateUserHandler createUserHandler,
            UpdateUserHandler updateUserHandler,
            DeleteUserHandler deleteUserHandler,
            GetUserByIdHandler getUserByIdHandler,
            UpdateAccountHandler updateAccountHandler)
        {
            _logger = logger;
            _passwordHasher = passwordHasher;
            _getAllUsersHandler = getAllUsersHandler;
            _getDataUserHandler = getDataUserHandler;
            _getAllRolesHandler = getAllRolesHandler;
            _createUserHandler = createUserHandler;
            _updateUserHandler = updateUserHandler;
            _deleteUserHandler = deleteUserHandler;
            _getUserByIdHandler = getUserByIdHandler;
            _updateAccountHandler = updateAccountHandler;

        }

        public async Task<IActionResult> Index(
            [FromQuery] UserQueryViewModel query)
        {
            var search = new UserSearch
            {
                Keyword = query.Keyword,
                UserName = query.UserName,
                Email = query.Email,
                FullName = query.FullName,
                Gender = query.Gender,
                RoleId = query.RoleId,
                SortBy = query.SortBy,
                SortDescending = query.SortDescending,
                Page = query.Page,
                PageSize = 10
            };

            ViewBag.Roles = await _getAllRolesHandler.Handle();

            var result = await _getDataUserHandler.Handle(search, CancellationToken.None);
            return View(result);
        }

        /// <summary>
        /// Yêu cầu quyền: USER.CREATE
        /// </summary>
        [HttpGet]
        [Permission("USER", "CREATE")]
        public async Task<IActionResult> Create()
        {
            var roles = await _getAllRolesHandler.Handle(CancellationToken.None);
            ViewBag.Roles = roles;
            return View(new CreateUserCommand());
        }

        /// <summary>
        /// Yêu cầu quyền: USER.CREATE
        /// </summary>
        [HttpPost]
        [Permission("USER", "CREATE")]
        public async Task<IActionResult> Create(CreateUserCommand command)
        {
            try
            {
                if (!CurrentUserId.HasValue)
                {
                    ModelState.AddModelError("", "Người dùng chưa đăng nhập");
                    var roles = await _getAllRolesHandler.Handle(CancellationToken.None);
                    ViewBag.Roles = roles;
                    return View(command);
                }

                command.PasswordHash = _passwordHasher.Hash(command.PasswordHash);
                command.CreatedBy = CurrentUserId.Value;
                await _createUserHandler.Handle(command, CancellationToken.None);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                var roles = await _getAllRolesHandler.Handle(CancellationToken.None);
                ViewBag.Roles = roles;
                return View(command);
            }
        }

        /// <summary>
        /// Yêu cầu quyền: USER.EDIT
        /// </summary>
        [HttpGet]
        [Permission("USER", "EDIT")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var user = await _getUserByIdHandler.Handle(new GetUserByIdQuery { UserId = id }, CancellationToken.None);
            if (user == null)
            {
                return NotFound();
            }
            
            var roles = await _getAllRolesHandler.Handle(CancellationToken.None);
            ViewBag.Roles = roles;
            
            // Map UserDto to UpdateUserCommand for the view
            var command = new UpdateUserCommand
            {
                Id = user.Id,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Gender = user.Gender,
                DateOfBirth = user.DateOfBirth,
                Address = user.Address,
                AvatarUrl = user.AvatarUrl,
                RoleIds = user.RoleIds?.ToList() ?? new List<Guid>()
            };

            return View(command);
        }

        /// <summary>
        /// Yêu cầu quyền: USER.EDIT
        /// </summary>
        [HttpPost]
        [Permission("USER", "EDIT")]
        public async Task<IActionResult> Edit(UpdateUserCommand command)
        {
             try
            {
                if (!CurrentUserId.HasValue)
                {
                    ModelState.AddModelError("", "Người dùng chưa đăng nhập");
                    var roles = await _getAllRolesHandler.Handle(CancellationToken.None);
                    ViewBag.Roles = roles;
                    return View(command);
                }

                //command = command with { UpdatedBy = CurrentUserId.Value };
                command.UpdatedBy = CurrentUserId.Value;
                await _updateUserHandler.Handle(command, CancellationToken.None);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                var roles = await _getAllRolesHandler.Handle(CancellationToken.None);
                ViewBag.Roles = roles;
                return View(command);
            }
        }

        /// <summary>
        /// Yêu cầu quyền: USER.DELETE
        /// </summary>
        [HttpPost]
        [Permission("USER", "DELETE")]
        public async Task<IActionResult> Delete(Guid id)
        {
             try
            {
                await _deleteUserHandler.Handle(new DeleteUserCommand { Id = id }, CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user");
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAccount(UpdateAccountCommand command)
        {
            try
            {
                if (!CurrentUserId.HasValue)
                {
                    return Unauthorized();
                }
                command.UpdatedBy = CurrentUserId.Value;
                await _updateAccountHandler.Handle(command, CancellationToken.None);
                return RedirectToAction("Profile", "Account");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating account");
                return RedirectToAction("Profile", "Account");
            }
        }

    }
}
