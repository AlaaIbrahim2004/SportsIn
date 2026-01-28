using SportsInDAL.Data;
using SportsInDAL.Data.DBContexts;
using SportsInDAL.Repositories.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SportsInDAL.Repositories.Implementations
{
    /// <summary>
    /// Implementation of Unit of Work with a Repository Cache (Dictionary).
    /// Optimized for memory efficiency and scalability.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDBContext _context;

        // Dictionary to store created repositories for reuse (The "Cache")
        private Dictionary<string, object> _repositories;

        public UnitOfWork(ApplicationDBContext context)
        {
            _context = context;
            _repositories = new Dictionary<string, object>();
        }

        /// <summary>
        /// Generic method to provide a repository instance.
        /// Checks the dictionary first, if not found, it creates and stores it.
        /// </summary>
        public IGenericRepository<T> GetRepository<T>() where T : class
        {
            // Use the name of the type as a key
            var type = typeof(T).Name;

            if (!_repositories.ContainsKey(type))
            {
                // Create a new instance of GenericRepository for type T
                var repositoryInstance = new GenericRepository<T>(_context);

                // Add it to our "Hash Table" / Dictionary
                _repositories.Add(type, repositoryInstance);
            }

            return (IGenericRepository<T>)_repositories[type];
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}