using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Users.Enums
{
    public enum enUserStatus:byte
    {
        Active=1,
        Inactive=2,
        Deleted=3
    }
}
