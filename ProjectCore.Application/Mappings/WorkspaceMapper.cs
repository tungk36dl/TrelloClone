using Trello.Application.Dtos.Workspaces;
using Trello.Domain.Entities;

namespace Trello.Application.Mappings
{
    public static class WorkspaceMapper
    {
        public static WorkspaceDto ToDto(Workspace workspace)
        {
            return new WorkspaceDto
            {
                Id = workspace.Id,
                Title = workspace.Title,
                Slug = workspace.Slug,
                Description = workspace.Description,
                CreatedDate = workspace.CreatedDate,
                CreatedBy = workspace.CreatedBy,
                UpdatedDate = workspace.UpdatedDate,
                UpdatedBy = workspace.UpdatedBy,
                Members = workspace.Members
            };
        }
    }
}
