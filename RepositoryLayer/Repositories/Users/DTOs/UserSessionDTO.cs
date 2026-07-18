using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryLayer.Repositories.UserPreferences.Enums;
using RepositoryLayer.Repositories.Users.Enums;

namespace RepositoryLayer.Repositories.Users.DTOs
{
    public class UserSessionDTO
    {
        public required int Id { get; init; }

        public required string UserName { get; init; }

        public required byte Role { get; init; }

        public required enPermissions Permissions { get; init; }

        public required enUserStatus Status { get; init; }

        public required enLanguage Language { get; init; }

        public required enTheme Theme { get; init; }

    }
}
