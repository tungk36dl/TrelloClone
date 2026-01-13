using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trello.Application.UseCases.Roles.Commands.CreateRole
{
    public sealed class CreateRoleCommand
    {
        public string RoleName { get; init; }
        public string? Description { get; init; }
        public Guid CreatedBy { get; set; }
        public List<Guid> PermissionIds { get; init; } = new();
    }
}
