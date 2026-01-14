using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trello.Application.Dtos.Boards;
using Trello.Domain.Entities;

namespace Trello.Application.Mappings
{
    public static class BoardMapper
    {
        public static BoardDto ToDto(Board board)
        {
            return new BoardDto
            {
                Id = board.Id,
                Title = board.Title,
                Slug = board.Slug,
                WorkspaceId = board.WorkspaceId,
                Columns = board.Columns,
                Members = board.Members
            };
        }
    }
}
