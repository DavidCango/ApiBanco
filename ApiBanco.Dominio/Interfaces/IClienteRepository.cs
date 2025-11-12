using ApiBanco.Dominio.Entities;

namespace ApiBanco.Dominio.Interfaces
{
    public interface IClienteRepository : IGenericRepository<Cliente>
    {
        Task<IEnumerable<Cliente>> GetAll();

        Task<Cliente?> GetById(int id);
    }
}