using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.CashSessions
{
    public class CashSessionRepository : Repository<CashSession>, ICashSessionRepository
    {

        public CashSessionRepository(SmartPOSDbContext context) : base(context)
        {

        }


    }
}
