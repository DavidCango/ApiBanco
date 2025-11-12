using ApiBanco.Dominio.Entities;
using ApiBanco.Dominio.Interfaces;
using ApiBanco.Infraestructura.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiBanco.Infraestructura.Repositories
{
    public class ClienteRepository : GenericRepository<Cliente>, IClienteRepository
    {
        public ClienteRepository(BancoDbContext context) : base(context) { }

        public override async Task<IEnumerable<Cliente>> GetAll()
        {
            return await _context.Cliente
                .Include(c => c.Persona)
                .Include(c => c.Cuentas)
                .ToListAsync();
        }

        public override async Task<Cliente?> GetById(int id)
        {
            return await _context.Cliente
                .Include(c => c.Persona)
                .Include(c => c.Cuentas)
                .FirstOrDefaultAsync(c => c.Id_Cliente == id);
        }
    }
}