using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Almacen_MIS.Data;
using Almacen_MIS.Dominio;

namespace Almacen_MIS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProveedoresController : ControllerBase
    {
        private readonly Almacen_MISContext _context;

        public ProveedoresController(Almacen_MISContext context)
        {
            _context = context;
        }

        [HttpGet("lista")]
        public async Task<IActionResult> Get()
        {
            return Ok(await _context.Proveedor.ToListAsync());
        }

        [HttpGet("listaReal")]
        public async Task<IActionResult> GetReal()
        {
            return Ok(await (
                from p in _context.Proveedor
                where p.Estado != "Inactivo"
                select p
            ).ToListAsync());
        }

        [HttpPost("crear")]
        public async Task<IActionResult> Post(string nombre, string codigo)
        {
            var existe = await (
                from p in _context.Proveedor
                where p.Codigo == codigo
                select p
            ).FirstOrDefaultAsync();

            if (existe != null)
                return BadRequest("Codigo existente");

            var proveedor = new Proveedor
            {
                Nombre = nombre,
                Codigo = codigo
            };

            _context.Proveedor.Add(proveedor);
            await _context.SaveChangesAsync();

            return Ok("Creado");
        }

        [HttpDelete("{codigo}")]
        public async Task<IActionResult> Delete(string codigo)
        {
            var proveedor = await (
                from p in _context.Proveedor
                where p.Codigo == codigo
                select p
            ).FirstOrDefaultAsync();

            if (proveedor == null)
                return NotFound();

            proveedor.Estado = "Inactivo";
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
