using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer
{
    public interface IRepository<T> where T : class
    {
        Task<T?> FindAsync(int Id);
        Task<T?> FindAsync(long Id);
        Task DeleteAsync(int Id);
        Task DeleteAsync(long Id);
        Task AddAsync(T entity);
        Task<Boolean> ExistsAsync(int Id);
        Task<int> SaveChangesAsync(); 
        EntityState GetEntityState(T entity);
        void ChangeAutoDetectChangesStatus(bool enabled = false);
    }
}
