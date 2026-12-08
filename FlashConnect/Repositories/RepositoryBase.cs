using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using FlashConnect.IRepositories;
using FlashConnect.Entities;

namespace FlashConnect.Repositories
{
    public class RepositoryBase<T> : IRepositoryBase<T> where T : BaseEntity
    {
        protected readonly Datacontext _context;
        public RepositoryBase(Datacontext context)
        {
            _context = context;
        }

        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }

        public async Task<T?> GetByIdAsync(string id)
        {
            var entity = await _context.Set<T>().FindAsync(id);
            if (entity == null || entity.isDelete) return null;
            return entity;
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _context.Set<T>().Where(e => !e.isDelete).ToListAsync();
        }

        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>().Where(e => !e.isDelete).FirstOrDefaultAsync(predicate);
        }

        public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>().Where(e => !e.isDelete).Where(predicate).ToListAsync();
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>().Where(e => !e.isDelete).AnyAsync(predicate);
        }

        public async Task<int> CountAsync()
        {
            return await _context.Set<T>().CountAsync(e => !e.isDelete);
        }

        public async Task UpdateByIdAsync(string id, T entity)
        {
            var existing = await _context.Set<T>().FindAsync(id);
            if (existing == null || existing.isDelete) return;
            _context.Entry(existing).CurrentValues.SetValues(entity);
        }

        public async Task DeleteByIdAsync(string id)
        {
            var entity = await _context.Set<T>().FindAsync(id);
            if (entity != null)
            {
                entity.isDelete = true;
            }
        }

        public async Task<bool> IsEmptyAsync(string id)
        {
            var entity = await _context.Set<T>().FindAsync(id);
            return entity == null;
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync() > 0);
        }
    }
}
