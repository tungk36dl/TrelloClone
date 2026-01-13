using Trello.Application.Common.Configuration;

namespace Trello.Infrastructure.Configuration
{
    public sealed class AdminRoleSeedConfig : IAdminRoleSeedConfig
    {
        public string Name { get; init; } = default!;
        public string? Description { get; init; }
    }
}
