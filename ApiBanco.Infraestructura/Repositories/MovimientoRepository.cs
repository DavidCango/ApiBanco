using ApiBanco.Dominio.Entities;
using ApiBanco.Dominio.Interfaces;
using ApiBanco.Infraestructura.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiBanco.Infraestructura.Repositories
{
    public class MovimientoRepository : GenericRepository<Movimiento>, IMovimientoRepository
    {
        public MovimientoRepository(BancoDbContext context) : base(context) { }

        public override async Task<IEnumerable<Movimiento>> GetAll()
        {
            return await _context.Movimientos
                .Include(c => c.Cuenta)
                 .ThenInclude(c => c.Cliente)
                 .ThenInclude(cli => cli.Persona)
                .ToListAsync();
        }

        public override async Task<Movimiento?> GetById(int id)
        {
            return await _context.Movimientos
                .Include(m => m.Cuenta)
                    .ThenInclude(c => c.Cliente)
                        .ThenInclude(cli => cli.Persona)
                .FirstOrDefaultAsync(m => m.Id_Movimiento == id);
        }
    }
}