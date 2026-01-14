using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trello.Domain.Enums
{
    public enum WorkspaceRole
    {
        Owner, // Owner là quyền cao nhất trong workspace, có thể quản lý tất cả các thành viên và thiết lập của workspace.
        Admin, // Admin có quyền quản lý nhiều chức năng trong workspace nhưng không toàn quyền như Owner.
        Member // Member là quyền cơ bản nhất, chỉ có thể tham gia và sử dụng các tài nguyên trong workspace mà không có quyền quản lý.
    }
}
