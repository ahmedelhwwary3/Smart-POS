using RepositoryLayer._Entities;
using RepositoryLayer.AuditLogs;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Users
{
    public class UserRepository : Repository<User>, IUserRepository
    {

        public UserRepository(SmartPOSDbContext context) : base(context)
        {

        }


    }
}
