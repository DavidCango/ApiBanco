using ApiBanco.Dominio.Entities;
using ApiBanco.Dominio.Interfaces;
using ApiBanco.Infraestructura.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiBanco.Infraestructura.Repositories
{
    public class CuentaRepository : GenericRepository<Cuenta>, ICuentaRepository
    {
        private readonly BancoDbContext _context;

        public CuentaRepository(BancoDbContext context) : base(context)
        {
            _context = context;
        }

        public override async Task<IEnumerable<Cuenta>> GetAll()
        {
            return await _context.Cuenta
                .Include(c => c.Cliente)
                    .ThenInclude(cl => cl.Persona)
                .Include(c => c.Movimientos)
                .ToListAsync();
        }

        public override async Task<Cuenta?> GetById(int id)
        {
            return await _context.Cuenta
                .Include(c => c.Cliente)
                    .ThenInclude(cl => cl.Persona)
                .Include(c => c.Movimientos)
                .FirstOrDefaultAsync(c => c.Id_Cuenta == id);
        }
    }

}