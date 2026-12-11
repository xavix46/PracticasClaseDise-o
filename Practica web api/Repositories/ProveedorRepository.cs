using Microsoft.EntityFrameworkCore;
using Practica_web_api.Data;
using Practica_web_api.Interfaces;
using Practica_web_api.Models;

namespace Practica_web_api.Repositories
{
    public class ProveedorRepository : IProveedorRepository
    {
        private readonly UsuarioDbContext _context;

        public ProveedorRepository(UsuarioDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Proveedor>> GetAllAsync()
        {
            return await _context.Proveedores
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Proveedor?> GetByIdAsync(int id)
        {
            return await _context.Proveedores
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Proveedor> AddAsync(Proveedor proveedor)
        {
            await _context.Proveedores.AddAsync(proveedor);

            return proveedor;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}