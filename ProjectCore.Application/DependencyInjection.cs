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
using Trello.Application.UseCases.Roles.Queries.GetRoleById;
using Trello.Application.UseCases.Roles.Queries.GetDataRoles;
using Trello.Application.UseCases.Permissions.Queries.GetAllPermissions;
using Trello.Application.UseCases.SeedData;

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
            
            // Role handlers
            services.AddScoped<GetAllRolesHandler>();
            services.AddScoped<GetDataRolesHandler>();
            services.AddScoped<GetRoleByIdHandler>();
            services.AddScoped<CreateRoleHandler>();
            services.AddScoped<UpdateRoleHandler>();
            services.AddScoped<DeleteRoleHandler>();

            // Permission handlers
            services.AddScoped<GetAllPermissionsHandler>();

            // Seed data handler
            services.AddScoped<SeedDataHandler>();

            return services;
        }
    }
}
