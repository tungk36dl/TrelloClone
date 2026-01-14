using Microsoft.Extensions.DependencyInjection;
using Trello.Application.UseCases.Users.Commands.CreateUser;
using Trello.Application.UseCases.Users.Commands.UpdateUserProfile;
using Trello.Application.UseCases.Users.Queries.GetUserById;
using Trello.Application.UseCases.Users.Queries.GetUserByUserNameOrEmail;
using Trello.Application.UseCases.Users.Queries.GetAllUsers;
using Trello.Application.UseCases.Users.Commands.UpdateUser;
using Trello.Application.UseCases.Users.Commands.DeleteUser;
using Trello.Application.UseCases.Users.Queries.GetDataUsers;
using Trello.Application.UseCases.Roles.Queries.GetAllRoles;
using Trello.Application.UseCases.Roles.Commands.CreateRole;
using Trello.Application.UseCases.Roles.Commands.UpdateRole;
using Trello.Application.UseCases.Roles.Commands.DeleteRole;
using Trello.Application.UseCases.Roles.Commands.AssignPermissionsToRole;
using Trello.Application.UseCases.Roles.Queries.GetRoleById;
using Trello.Application.UseCases.Roles.Queries.GetDataRoles;
using Trello.Application.UseCases.Permissions.Queries.GetAllPermissions;
using Trello.Application.UseCases.SeedData;
using Trello.Application.UseCases.Workspaces.Commands.CreateWorkspace;
using Trello.Application.UseCases.Workspaces.Commands.UpdateWorkspace;
using Trello.Application.UseCases.Workspaces.Commands.DeleteWorkspace;
using Trello.Application.UseCases.Workspaces.Queries.GetWorkspaceById;
using Trello.Application.UseCases.Workspaces.Queries.GetAllWorkspaces;
using Trello.Application.UseCases.Workspaces.Queries.GetDataWorkspaces;
using Trello.Application.UseCases.Boards.Commands.CreateBoard;
using Trello.Application.UseCases.Boards.Commands.UpdateBoard;
using Trello.Application.UseCases.Boards.Commands.DeleteBoard;
using Trello.Application.UseCases.Boards.Queries.GetBoardById;
using Trello.Application.UseCases.Boards.Queries.GetAllBoards;
using Trello.Application.UseCases.Boards.Queries.GetDataBoards;
using Trello.Application.UseCases.Columns.Commands.CreateColumn;
using Trello.Application.UseCases.Columns.Commands.UpdateColumn;
using Trello.Application.UseCases.Columns.Commands.DeleteColumn;
using Trello.Application.UseCases.Columns.Queries.GetColumnById;
using Trello.Application.UseCases.Columns.Queries.GetAllColumns;
using Trello.Application.UseCases.Columns.Queries.GetDataColumns;
using Trello.Application.UseCases.Cards.Commands.CreateCard;
using Trello.Application.UseCases.Cards.Commands.UpdateCard;
using Trello.Application.UseCases.Cards.Commands.DeleteCard;
using Trello.Application.UseCases.Cards.Commands.MoveCard;
using Trello.Application.UseCases.Cards.Queries.GetCardById;
using Trello.Application.UseCases.Cards.Queries.GetAllCards;
using Trello.Application.UseCases.Cards.Queries.GetDataCards;
using Trello.Application.UseCases.Users.Commands.UpdateAccount;

namespace Trello.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // User handlers
            services.AddScoped<LoginUserHandler>();
            services.AddScoped<CreateUserHandler>();
            services.AddScoped<UpdateUserProfileHandler>();
            services.AddScoped<GetUserByIdHandler>();
            services.AddScoped<GetUserByUserNameEmailHandler>();
            services.AddScoped<GetAllUsersHandler>();
            services.AddScoped<UpdateUserHandler>();
            services.AddScoped<DeleteUserHandler>();
            services.AddScoped<GetDataUserHandler>();
            services.AddScoped<UpdateAccountHandler>();

            // Role handlers
            services.AddScoped<GetAllRolesHandler>();
            services.AddScoped<GetDataRolesHandler>();
            services.AddScoped<GetRoleByIdHandler>();
            services.AddScoped<CreateRoleHandler>();
            services.AddScoped<UpdateRoleHandler>();
            services.AddScoped<DeleteRoleHandler>();
            services.AddScoped<AssignPermissionsToRoleHandler>();

            // Permission handlers
            services.AddScoped<GetAllPermissionsHandler>();

            // Workspace handlers
            services.AddScoped<CreateWorkspaceHandler>();
            services.AddScoped<UpdateWorkspaceHandler>();
            services.AddScoped<DeleteWorkspaceHandler>();
            services.AddScoped<GetWorkspaceByIdHandler>();
            services.AddScoped<GetAllWorkspacesHandler>();
            services.AddScoped<GetDataWorkspacesHandler>();

            // Board handlers
            services.AddScoped<CreateBoardHandler>();
            services.AddScoped<UpdateBoardHandler>();
            services.AddScoped<DeleteBoardHandler>();
            services.AddScoped<GetBoardByIdHandler>();
            services.AddScoped<GetAllBoardsHandler>();
            services.AddScoped<GetDataBoardsHandler>();

            // Column handlers
            services.AddScoped<CreateColumnHandler>();
            services.AddScoped<UpdateColumnHandler>();
            services.AddScoped<DeleteColumnHandler>();
            services.AddScoped<GetColumnByIdHandler>();
            services.AddScoped<GetAllColumnsHandler>();
            services.AddScoped<GetDataColumnsHandler>();

            // Card handlers
            services.AddScoped<CreateCardHandler>();
            services.AddScoped<UpdateCardHandler>();
            services.AddScoped<DeleteCardHandler>();
            services.AddScoped<MoveCardHandler>();
            services.AddScoped<GetCardByIdHandler>();
            services.AddScoped<GetAllCardsHandler>();
            services.AddScoped<GetDataCardsHandler>();

            // Seed data handler
            services.AddScoped<SeedDataHandler>();

            return services;
        }
    }
}
