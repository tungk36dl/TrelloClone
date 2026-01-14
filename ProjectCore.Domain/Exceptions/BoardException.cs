using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trello.Domain.Exceptions
{
    public abstract class BoardException : DomainException
    {
        protected BoardException(string message) : base(message)
        {
        }
    }

    public class BoardNotFoundException : BoardException
    {
        public BoardNotFoundException(Guid boardId) : base($"Không tìm thấy bảng với Id:  {boardId}")
        {
        }
    }
}
