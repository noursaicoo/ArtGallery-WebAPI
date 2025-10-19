using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApplication1.appdbcontext;
using WebApplication1.Repos.interfaces;

namespace WebApplication1.Repos.implmentation
{
    public class GenaricRepe<T> : IGenaricRepo<T> where T : class
    {
        private readonly DbContext _context;

        private readonly DbSet<T> _dbset;

        public GenaricRepe(DbContext context)
        {
            _context = context;
            _dbset = _context.Set<T>();
        }

        public async Task Add(T item)
        {
            await _dbset.AddAsync(item);
        }

        public async Task DeleteById(int id)
        {
            var rr = await _dbset.FindAsync(id);
            _dbset.Remove(rr);
        }

        public async Task<List<T>> GetAll()
        {
            var rr = await _dbset.ToListAsync();
            return (rr);
        }

        public async Task<T> GetById(int id)
        {
            var rr = await _dbset.FindAsync(id);
            
            return (rr);
        }

        public void savechanges()
        {
            _context.SaveChanges();
        }

        public void Update(T item)
        {
             _dbset.Update(item);
        }

        
    }
}
