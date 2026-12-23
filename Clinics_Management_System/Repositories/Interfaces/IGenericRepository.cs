using Clinics_Management_System.Entities;
using System.Linq.Expressions;

namespace Clinics_Management_System.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T:BaseEntity 
    {
        Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);
        Task<T?> GetByIdAsync(int id ,CancellationToken ct = default);
        Task<int> AddAsync(T entity, CancellationToken ct = default);
        Task<int>DeleteAsync(T entity, CancellationToken ct = default);
        Task<int> UpdateAsync(T entity, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<T, bool>> expression, CancellationToken ct = default);
    }
}
