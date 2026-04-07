using Microsoft.EntityFrameworkCore;
using SportsInDAL.Data;
using SportsInDAL.Data.DBContexts;
using SportsInDAL.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SportsInDAL.Repositories.Implementations
{
    /// <summary>
    /// Generic Repository implementation using Entity Framework Core.
    /// </summary>
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly ApplicationDBContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(ApplicationDBContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(params object[] keyValues)
        {
            return await _dbSet.FindAsync(keyValues);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            // AsNoTracking is used for performance in read-only scenarios
            return await _dbSet.AsNoTracking().ToListAsync();
        }

        public IQueryable<T> GetQueryable()
        {
            // Returns the dbSet as IQueryable for the service layer to extend
            return _dbSet.AsNoTracking();
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }
    }
}
