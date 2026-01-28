using System;
using System.Threading.Tasks;

namespace SportsInDAL.Repositories.Interfaces
{
    /// <summary>
    /// Strategic Unit of Work interface using Repository Factory pattern.
    /// This avoids bloating the interface with dozens of properties.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        // Dynamic method to get any repository based on Entity Type
        IGenericRepository<T> GetRepository<T>() where T : class;

        // Persists all changes in a single transaction
        Task<int> CompleteAsync();
    }
}