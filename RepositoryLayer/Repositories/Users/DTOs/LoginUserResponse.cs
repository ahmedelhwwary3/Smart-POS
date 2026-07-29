using RepositoryLayer.Enums;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using RepositoryLayer.Repositories.UserPreferences.Enums;
using RepositoryLayer.Repositories.Users.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Users.DTOs
{
    public class LoginUserResponse
    {
        public int Id { get; init; }

        public string UserName { get; init; } 

        public enRole Role { get; init; }

        public enPermissions Permissions { get; init; }

        public enRecordStatus Status { get; init; }

        public enLanguage? Language { get; init; }

        public enTheme? Theme { get; init; }
         
        public bool HasPermission(enPermissions permission)
            => (Permissions & permission) == permission;
         
    }
}
