using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Users.Enums
{
    public enum enChangePasswordStatus
    {
        PasswordNotChanged=1,
        InvalidLength=2,
        Succeeded=2,
        UserNotFound=3
    }
}
