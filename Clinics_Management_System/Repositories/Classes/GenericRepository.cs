using Clinics_Management_System.Contexts;
using Clinics_Management_System.Entities;
using Clinics_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Clinics_Management_System.Repositories.Classes
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext _dbContext;

        protected readonly DbSet<T> _set;
        public GenericRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
            _set = dbContext.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
        {
            return await _set.AsNoTracking().ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id ,CancellationToken ct = default)
        {
            return await _set.FindAsync([id], ct);
        }


        public async Task<int> AddAsync(T entity, CancellationToken ct = default)
        {
            _set.Add(entity);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(T entity, CancellationToken ct = default)
        {
            _set.Remove(entity);
            return await _dbContext.SaveChangesAsync(ct);
        }

        

        public async Task<int> UpdateAsync(T entity, CancellationToken ct = default)
        {
            _set.Update(entity);
            return await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> expression, CancellationToken ct = default)
        {
            return await _set.AnyAsync(expression, ct);
        }
    }
}
