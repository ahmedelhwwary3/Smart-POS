using RepositoryLayer.Entities;
using RepositoryLayer.People.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryLayer.UserPreferences.Enums; 

namespace RepositoryLayer.Users.DTOs
{
    public class UserSessionDTO
    {
        public required int Id { get; init; }

        public required string UserName { get; init; }

        public required byte Role { get; init; }

        public required long Permissions { get; init; }

        public required enPersonStatus Status { get; init; }

        public required enLanguage Language { get; init; }

        public required enThemeMode Theme { get; init; }

    }
}
