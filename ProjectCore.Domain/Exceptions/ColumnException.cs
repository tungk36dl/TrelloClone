using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trello.Domain.Exceptions
{
    public abstract class ColumnException : DomainException
    {
        protected ColumnException(string messege) : base(messege) { }
    }

    public sealed class  ColumnNotFoundException : ColumnException
    {
        public ColumnNotFoundException() : base("Column not found.") { }
    }

    public sealed class ColumnAlreadyExistsException : ColumnException
    {
        public ColumnAlreadyExistsException() : base("Column already exists.") { }
    }

    public sealed class ColumnInvalidOperationException : ColumnException
    {
        public ColumnInvalidOperationException(string messege) : base(messege) { }
    }
}
