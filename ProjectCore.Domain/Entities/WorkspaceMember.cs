using Trello.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trello.Domain.Entities
{
    public class WorkspaceMember : DomainEntity<Guid>
    {
        public Guid WorkspaceId { get; private set; }
        public Guid UserId { get; private set; }
        public WorkspaceRole WorkspaceRole { get; private set; }
        protected WorkspaceMember() { }
        public WorkspaceMember(
            Guid workspaceId,
            Guid userId)
        {
            Id = Guid.NewGuid();
            WorkspaceId = workspaceId;
            UserId = userId;
        }

        public WorkspaceMember(Guid workspaceId, Guid userId, WorkspaceRole workspaceRole)
        {
            Id = Guid.NewGuid();
            WorkspaceId = workspaceId;
            UserId = userId;
            WorkspaceRole = workspaceRole;
        }

    }

}
