using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Repositories.CashSessions.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected SmartPOSDbContext Context;

        public Repository(SmartPOSDbContext context)
        {
            Context = context;
        }
        public async Task AddAsync(T entity)
        {
            await Context.AddAsync(entity);
        }

        public void ChangeAutoDetectChangesStatus(bool enabled = false)
        {
            Context.ChangeTracker.AutoDetectChangesEnabled=enabled;
        }

        public async Task DeleteAsync(int Id)
        {
            var entity = await FindAsync(Id);
            if(entity != null)
                Context.Remove(entity);
        }

        public async Task DeleteAsync(long Id)
        {
            var entity = await FindAsync(Id);
            if (entity != null)
                Context.Remove(entity);
        }

        public async Task<bool> ExistsAsync(int Id)
        {
            return await Context.Set<T>()
                .AnyAsync(e => EF.Property<int>(e, "Id") == Id);
        }

        public async Task<T?> FindAsync(int Id)
        {
            return await Context.FindAsync<T>(Id);
        }

        public async Task<T?> FindAsync(long Id)
        {
            return await Context.FindAsync<T>(Id);
        }

        public EntityState GetEntityState(T entity)
        {
            return Context.Entry(entity).State;
        }

        public async Task<int> SaveChangesAsync()
        {
           return await Context.SaveChangesAsync();
        } 
    }
}
