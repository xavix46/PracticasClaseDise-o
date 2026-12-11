using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Practica_web_api.Interfaces;
using Practica_web_api.Models;

namespace Practica_web_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProveedoresController : ControllerBase
    {
        private readonly IProveedorService _service;

        public ProveedoresController(IProveedorService service)
        {
            _service = service;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CrearProveedor([FromBody] Proveedor proveedor)
        {
            var nuevoProveedor = await _service.CrearProveedorAsync(proveedor);

            return CreatedAtAction(nameof(CrearProveedor),
                new { id = nuevoProveedor.Id }, nuevoProveedor);
        }
    }
}