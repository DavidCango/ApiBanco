using ApiBanco.Dominio.Entities;
using ApiBanco.Dominio.Interfaces;
using ApiBanco.Infraestructura.Data;

namespace ApiBanco.Infraestructura.Repositories
{
    public class PersonaRepository : GenericRepository<Persona>, IPersonaRepository
    {
        public PersonaRepository(BancoDbContext context) : base(context) { }
    }
}
