
using BlazorWebAppNew.Data;
using Microsoft.EntityFrameworkCore;

namespace BlazorWebAppNew.Repository
{
    public class Repository : IRepository
    {
        private readonly EmployeeDBContext _context;
        public Repository(EmployeeDBContext context)
        {
            _context = context;
        }

        public async Task AddAsync<T>(T entity) where T : class
        {
            _context.Set<T>().Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync<T>(int id) where T : class
        {
            var entityResult = await _context.Set<T>().FindAsync(id);
            if(entityResult != null)
            {
                _context.Set<T>().Remove(entityResult);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync<T>() where T : class
        {
            return await _context.Set<T>().ToListAsync();
        }

        public async Task<T?> GetByIdAsync<T>(int id) where T : class
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public Task UpdateAsync<T>(T entity) where T : class
        {
            _context.Set<T>().Update(entity);
            return _context.SaveChangesAsync();
        }
    }
}
