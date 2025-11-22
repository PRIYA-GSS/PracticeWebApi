using PracticeWebApi.DataAccess.Context;
using PracticeWebApi.Interfaces.IRepositories;
using Microsoft.EntityFrameworkCore;
namespace PracticeWebApi.DataAccess.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T:class
    {
        private readonly AppDbContext _context;
        public BaseRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IList<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }
        public async Task<T> GetByIdAsync(int id)
        {

            var entity = await _context.Set<T>().FindAsync(id);
            if (entity == null)
                throw new Exception("Inavalid id");
            return entity;
        }
        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(T entity)
        {
           
            _context.Set<T>().Update(entity);

            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id);
            if (entity == null) throw new Exception("invalid id");

            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
