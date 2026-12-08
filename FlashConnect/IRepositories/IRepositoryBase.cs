using System.Linq.Expressions;
using FlashConnect.Entities;

namespace FlashConnect.IRepositories
{
    public interface IRepositoryBase<T> where T : BaseEntity
    {
        Task AddAsync(T entity);
        Task<T?> GetByIdAsync(string id);
        Task<List<T>> GetAllAsync();
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
        Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
        Task<int> CountAsync();
        Task UpdateByIdAsync(string id, T entity);
        Task DeleteByIdAsync(string id);
        Task<bool> IsEmptyAsync(string id);
        Task<bool> SaveChangesAsync();
    }
}
