using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Security;
public class CustomIdentityUser :IdentityUser
{
    public string FullName { get; set; }
    public string About { get; set; }

}
