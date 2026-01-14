using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trello.Domain.Entities;

namespace Trello.Application.Dtos.Columns
{
    public sealed class ColumnDto : Column
    {
        public Guid Id { get; set; }
        public Guid BoardId { get; set; }
        public string Title { get; set; } = null!;
        public IReadOnlyCollection<Card> Cards { get; set; } = null!;
    }
}
