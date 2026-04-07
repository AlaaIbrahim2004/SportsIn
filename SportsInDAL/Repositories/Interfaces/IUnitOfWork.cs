using SportsInDAL.Repositories.Interfaces;

namespace SportsInDAL.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        //IGenericRepository<ActivityLog> ActivityLogs { get; }
        // Dynamic method to get any repository based on Entity Type
        IGenericRepository<T> GetRepository<T>() where T : class;

        Task<int> CompleteAsync(); //  SaveChanges 
    }
}
