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
        InvalidPassword=2, 
        UserNotFound=3,
        NotMatchedPasswords=4 ,
        IncorrectCurrent=5 ,
        InvalidLength=6 ,
        Succeeded = 7
    }
}
