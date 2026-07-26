using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryLayer.Repositories.UserPreferences.Enums;
using RepositoryLayer.Repositories.Users.Enums;
using RepositoryLayer.Repositories.CashSessions.DTOs;

namespace RepositoryLayer.Repositories.Users.DTOs
{
    public class UserSessionDTO
    {
        public int Id { get; init; }

        public string UserName { get; init; }

        public string PasswordHash { get; init; }

        public byte Role { get; init; }

        public enPermissions Permissions { get; init; }

        public enUserStatus Status { get; init; }

        public enLanguage Language { get; init; }

        public enTheme Theme { get; init; }

        public DateTime PasswordChangedAt { get; init; }

        public int? PasswordExpirationDays { get; init; } 

    }
}
