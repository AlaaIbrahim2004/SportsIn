using SportsInDAL.Data.DBContexts;
using SportsInDAL.Repositories.Implementations;
using SportsInDAL.Repositories.Interfaces;

namespace SportsInDAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDBContext _context;
        public IPostRepository Posts { get; private set; }
        private Dictionary<string, object> _repositories;

        //public IGenericRepository<ActivityLog> ActivityLogs { get; private set; }

        public UnitOfWork(ApplicationDBContext context)
        {
            _context = context;
            _repositories = new Dictionary<string, object>();
            Posts = new PostRepository(_context);
            //ActivityLogs = new GenericRepository<ActivityLog>(_context);
        }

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

        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();
        public void Dispose() => _context.Dispose();

       
    }
}
