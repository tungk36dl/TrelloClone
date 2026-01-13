using Trello.Domain.Interfaces;

namespace Trello.Domain.Interfaces.RoleRepository
{
    public class RoleSearch : SearchBase
    {
        public string? Name { get; set; }
    }
}
