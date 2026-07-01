using RepositoryLayer._Entities;
using RepositoryLayer.AuditLogs;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.People
{
    public class PersonRepository : Repository<Person>, IPersonRepository
    {

        public PersonRepository(SmartPOSDbContext context) : base(context)
        {

        }


    }
}
