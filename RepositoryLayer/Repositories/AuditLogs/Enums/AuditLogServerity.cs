using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.AuditLogs.Enums
{
    public enum enAuditLogSeverity : byte
    {
        Information = 1,
        Warning = 2,
        Critical = 3
    }
}
