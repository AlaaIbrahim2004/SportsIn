using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SportsInDAL.Repositories.Interfaces
{
    /// <summary>
    /// Generic Repository interface for basic CRUD operations.
    /// This helps to decouple data access from business logic.
    /// </summary>
    /// <typeparam name="T">The type of the entity.</typeparam>
    public interface IGenericRepository<T> where T : class
    {
        // Find a single entity by its primary key
        Task<T?> GetByIdAsync(params object[] keyValues);

        // Retrieve all entities of this type
        Task<IEnumerable<T>> GetAllAsync();

        // Expose IQueryable to build complex queries (Search/Pagination) in Service layer
        IQueryable<T> GetQueryable();

        // Add a new entity to the tracking context
        Task AddAsync(T entity);

        // Mark an entity as modified
        void Update(T entity);

        // Mark an entity for deletion
        void Delete(T entity);
    }
}
