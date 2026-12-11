using Practica_web_api.Models;

namespace Practica_web_api.Interfaces
{
    public interface IProveedorRepository
    {
        Task<IEnumerable<Proveedor>> GetAllAsync();

        Task<Proveedor?> GetByIdAsync(int id);

        Task<Proveedor> AddAsync(Proveedor proveedor);

        Task SaveChangesAsync();
    }
}