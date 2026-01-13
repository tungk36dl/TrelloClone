using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trello.Domain.Exceptions
{
    public class WorkspaceException : DomainException
    {
        public WorkspaceException(string message) : base(message)
        {
        }

    }
}
