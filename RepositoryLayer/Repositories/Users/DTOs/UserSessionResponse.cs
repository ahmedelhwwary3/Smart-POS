using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryLayer.Repositories.UserPreferences.Enums;
using RepositoryLayer.Repositories.Users.Enums;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using RepositoryLayer.Repositories.Users.Enums;
using RepositoryLayer.Enums;

namespace RepositoryLayer.Repositories.Users.DTOs
{
    public class UserSessionResponse
    {
        public int Id { get; set; }

        public string UserName { get; set; }

        public string PasswordHash { get; set; }

        public enRole Role { get; init; }

        public enPermissions Permissions { get; set; }

        public enRecordStatus Status { get; set; }

        public enLanguage? Language { get; set; }

        public enTheme? Theme { get; set; }

        public DateTime PasswordChangedAt { get; set; }

        public int? PasswordExpirationDays { get; set; } 

    }
}
