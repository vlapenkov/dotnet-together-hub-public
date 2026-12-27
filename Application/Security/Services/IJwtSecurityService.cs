using Domain.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Services;
public interface IJwtSecurityService
{
    string CreateToken(CustomIdentityUser user);
}
