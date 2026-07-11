using RepositoryLayer.Entities;
using RepositoryLayer.Users.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Users
{
    public interface IUserRepository:IRepository<User>
    {
        Task<User?> GetUserSessionByUserNameAsync(string userName);
        Task<bool> HasOpenShiftAsync(int Id);
    }
}
