using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trello.Domain.Entities;

namespace Trello.Application.Dtos.Boards
{
    public sealed class BoardDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string Slug { get; set; }
        public Guid WorkspaceId { get; set; }
        public IReadOnlyCollection<Column> Columns { get; set; } = null!;
        public IReadOnlyCollection<BoardMember> Members { get; set; } = null!;
        
    }
}
