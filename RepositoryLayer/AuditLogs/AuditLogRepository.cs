using RepositoryLayer._Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.AuditLogs
{
    internal class AuditLogRepository:Repository<AuditLog>,IAuditLogRepository
    { 

        public AuditLogRepository(SmartPOSDbContext context):base(context)
        {

        }


    }
}
