using ApiBanco.Dominio.Entities;

namespace ApiBanco.Dominio.Interfaces
{
    public interface IMovimientoRepository : IGenericRepository<Movimiento>
    {
        Task<IEnumerable<Movimiento>> GetAll();

        Task<Movimiento?> GetById(int id);
    }
}
