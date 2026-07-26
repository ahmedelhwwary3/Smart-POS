using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Authentication.Enums
{
    public enum enLoginStatus
    {
        Succeeded = 1,
        Inactive = 2,
        InvalidCredentials = 3,
        PasswordExpired=4
    }
}
