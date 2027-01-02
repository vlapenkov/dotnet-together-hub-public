using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Exceptions;
public class OrganizerException : Exception
{
    public OrganizerException(string message)
        : base(message) { }

    public OrganizerException(string username, object key)
        : base($"У пользователя {username} нет прав ({key})") { }
}