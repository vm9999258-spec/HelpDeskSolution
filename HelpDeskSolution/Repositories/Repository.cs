using HelpDeskSolution.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskSolution.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _db;
        public Repository(AppDbContext db) { _db = db; }

        public virtual async Task<T?> GetByIdAsync(Guid id)
        {
            return await _db.Set<T>().FindAsync(id);
        }

        public virtual IQueryable<T> Query() => _db.Set<T>().AsQueryable();

        public virtual async Task AddAsync(T entity) => await _db.Set<T>().AddAsync(entity);

        public virtual void Update(T entity) => _db.Set<T>().Update(entity);

        public virtual void Delete(T entity) => _db.Set<T>().Remove(entity);
    }
}
