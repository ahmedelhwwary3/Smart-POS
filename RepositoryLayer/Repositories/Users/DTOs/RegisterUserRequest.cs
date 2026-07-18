using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Users.DTOs
{
    public class RegisterUserRequest
    {
        public string Password { get; set; }

        public string UserName { get; set; }
    }
}
