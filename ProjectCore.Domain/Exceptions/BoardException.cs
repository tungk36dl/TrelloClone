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

    public class NotAccessException : BoardException
    {
        public NotAccessException(Guid boardId, Guid userId) : base($"Người dùng với Id: {userId} không có quyền truy cập bảng với Id: {boardId}")
        {
        }
    }

    public class NotFoundMemberException : BoardException
    {
        public NotFoundMemberException(Guid boardId, Guid userId) : base($"Người dùng với Id: {userId} không phải là thành viên của bảng với Id: {boardId}")
        {
        }
    }

    public class OwnerCannotBeRemovedException : BoardException
    {
        public OwnerCannotBeRemovedException() : base($"Không thể xóa chủ sở hữu ")
        {
        }
    }

    public class AdminCannotBeRemovedException : BoardException
    {
        public AdminCannotBeRemovedException() : base($"Không thể xóa quản trị viên ")
        {
        }
    }
}
