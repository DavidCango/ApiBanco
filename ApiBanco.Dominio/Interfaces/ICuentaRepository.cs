using ApiBanco.Dominio.Entities;

namespace ApiBanco.Dominio.Interfaces
{
    public interface ICuentaRepository : IGenericRepository<Cuenta>
    {
        Task<IEnumerable<Cuenta>> GetAll();
        Task<Cuenta?> GetById(int id);
    }
}
