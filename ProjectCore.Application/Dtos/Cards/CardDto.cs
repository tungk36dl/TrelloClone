using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trello.Domain.Entities;

namespace Trello.Application.Dtos.Cards
{
    public class CardDto : Card
    {
        public Guid Id { get; set; }
        public Guid BoardId { get; set; }
        public Guid ColumnId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public IReadOnlyCollection<CardMember> Members { get; set; } = null!;

    }
}
