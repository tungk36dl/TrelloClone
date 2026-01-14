using Trello.Domain.Enums;
using Trello.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trello.Domain.Entities
{
    public class Workspace : DomainEntity<Guid>
    {
        public string Title { get; private set; }
        public string Slug { get; private set; }
        public string? Description { get; private set; }
        public bool IsPersonal { get; private set; }

        private readonly List<WorkspaceMember> _members = new();
        public IReadOnlyCollection<WorkspaceMember> Members => _members;

        protected Workspace() { }
        public Workspace(Guid id, string title, Guid ownerId, string? description = null)
            : base(id, ownerId)
        {
            Title = title;
            Slug = GenerateSlug(title);
            Description = description;
            _members.Add(new WorkspaceMember(Id, ownerId, WorkspaceRole.Owner));
        }

        public Workspace(Guid id, string title, bool isPersonal, Guid ownerId, string? description = null)
            : base(id, ownerId)
        {
            Title = title;
            Slug = GenerateSlug(title);
            Description = description;
            IsPersonal = isPersonal;
            _members.Add(new WorkspaceMember(Id, ownerId, WorkspaceRole.Owner));
        }

        public void AddMember(Guid userId, WorkspaceRole role)
        {
            if (_members.Any(m => m.UserId == userId))
            {
                throw new WorkspaceException("User is already a member of the workspace.");
            }
            var member = new WorkspaceMember( Id, userId, role);
            _members.Add(member);
        }

        public void RemoveMember(Guid userId)
        {
            var member = _members.FirstOrDefault(m => m.UserId == userId);
            if (member == null){
                throw new WorkspaceException("User is not a member of the workspace.");
            }
            if(member.WorkspaceRole == WorkspaceRole.Owner)
            {
                throw new WorkspaceException("Cannot remove the owner of the workspace.");
            }
            _members.Remove(member);
        }

        public void UpdateDetails(string title, string? description, Guid userId)
        {
            Title = title;
            Slug = GenerateSlug(title);
            Description = description;
            MarkUpdated(userId);
        }

        private static string GenerateSlug(string title)
            => title.ToLower().Trim().Replace(" ", "-");
    }

}
