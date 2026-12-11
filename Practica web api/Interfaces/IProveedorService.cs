using Practica_web_api.Models;

namespace Practica_web_api.Interfaces
{
    public interface IProveedorService
    {
        Task<IEnumerable<Proveedor>> ObtenerTodosAsync();

        Task<Proveedor?> BuscarPorIdAsync(int id);

        Task<Proveedor> CrearProveedorAsync(Proveedor proveedor);
    }
}