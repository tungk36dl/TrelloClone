using System;
using System.Collections.Generic;

namespace Trello.Application.UseCases.Roles.Commands.AssignPermissionsToRole
{
    public sealed class AssignPermissionsToRoleCommand
    {
        public Guid RoleId { get; init; }
        public List<Guid> PermissionIds { get; init; } = new();
        public Guid UpdatedBy { get; set; }
    }
}