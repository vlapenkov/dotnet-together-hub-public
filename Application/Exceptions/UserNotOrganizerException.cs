using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Exceptions;
public class UserNotOrganizerException : OrganizerException
{
    public UserNotOrganizerException(string username, Guid topicId)
        : base(username, topicId) { }
}