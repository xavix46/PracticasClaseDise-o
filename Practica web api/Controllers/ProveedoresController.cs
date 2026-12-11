using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Practica_web_api.Data;
using Practica_web_api.Models;

namespace Practica_web_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProveedoresController : ControllerBase
    {
        private readonly UsuarioDbContext _context;

        public ProveedoresController(UsuarioDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CrearProveedor([FromBody] Proveedor proveedor)
        {
            proveedor.Id = 0;

            _context.Proveedores.Add(proveedor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(CrearProveedor),
                new { id = proveedor.Id }, proveedor);
        }
    }
}