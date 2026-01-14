using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trello.Application.Dtos.Columns;
using Trello.Domain.Entities;

namespace Trello.Application.Mappings
{
    public static class ColumnMapper
    {
        public static ColumnDto ToDto(Column column)
        {
            return new ColumnDto
            {
                Id = column.Id,
                Title = column.Title,
                BoardId = column.BoardId,
                Cards = column.Cards
            };
        }
    }
}
