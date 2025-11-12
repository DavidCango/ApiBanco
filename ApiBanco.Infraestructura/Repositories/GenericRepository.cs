using ApiBanco.Dominio.Interfaces;
using ApiBanco.Infraestructura.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiBanco.Infraestructura.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly BancoDbContext _context;

        public GenericRepository(BancoDbContext context)
        {
            _context = context;
        }

        public virtual async Task<IEnumerable<T>> GetAll() =>
            await _context.Set<T>().ToListAsync();

        public virtual async Task<T> GetById(int id) =>
            await _context.Set<T>().FindAsync(id);

        public async Task Add(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task Update(T entity)
        {
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            T entity = await GetById(id);
            if (entity != null)
            {
                _context.Set<T>().Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}