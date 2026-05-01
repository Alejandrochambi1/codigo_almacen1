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
    public class AlmacenesController : ControllerBase
    {
        private readonly Almacen_MISContext _context;

        public AlmacenesController(Almacen_MISContext context)
        {
            _context = context;
        }

        // GET: api/Almacenes
        [HttpGet("lista")]
        public async Task<IActionResult> GetAlmacen()
        {
            return Ok(await _context.Almacen.ToListAsync());
        }

        [HttpGet("listaReal")]
        public async Task<IActionResult> GetAlmacenReal()
        {
            return Ok(await (from a in _context.Almacen
                              where a.Estado != "Inactivo"
                              select a).ToListAsync());
        }

        [HttpGet("buscar/{code}")]
        public async Task<IActionResult> GetAlmacen(string code)
        {
            var almacen = await (from a in _context.Almacen
                                 where a.Codigo == code
                                 select a).FirstOrDefaultAsync();

            if (almacen == null)
            {
                return NotFound();
            }

            return Ok(almacen);
        }

        [HttpGet("buscarReal/{code}")]
        public async Task<IActionResult> GetAlmacenReal(string code)
        {
            var almacen = await (from a in _context.Almacen
                                 where a.Codigo == code && a.Estado != "Inactivo"
                                 select a).FirstOrDefaultAsync();

            if (almacen == null)
            {
                return NotFound();
            }

            return Ok(almacen);
        }

        [HttpPut("{codigo}")]
        public async Task<IActionResult> PutAlmacen(string codigo, string nombre)
        {
            Almacen almacen = await (from a in _context.Almacen
                                     where a.Codigo == codigo && a.Estado != "Inactivo"
                                     select a).FirstOrDefaultAsync();

            if (almacen == null)
                return NotFound($"Almacen {codigo} no encontrado");

            almacen.Nombre = nombre;
            await _context.SaveChangesAsync();

            return Ok($"Almacen {codigo} actualizado");
        }

        [HttpPost("crear")]
        public async Task<IActionResult> PostAlmacen(string nombre, string codigo)
        {
            Almacen almacenbuscado = await(from a in _context.Almacen
                                           where a.Codigo == codigo
                                           select a).FirstOrDefaultAsync();
            if (almacenbuscado != null)
                return BadRequest("El codigo ya existe en la base de datos");
            Almacen almacen = new Almacen() 
            {
                Codigo = codigo,
                Nombre = nombre,
                Estado = "Activo"
            };
            _context.Almacen.Add(almacen);
            await _context.SaveChangesAsync();

            return StatusCode(201, new { mensaje = "Creado con exito"});
        }

        [HttpDelete("{codigo}")]
        public async Task<IActionResult> DeleteAlmacen(string codigo)
        {
            var almacen = await (from a in _context.Almacen
                                 where a.Codigo == codigo
                                 select a).FirstOrDefaultAsync();
            if (almacen == null)
            {
                return NotFound("El codigo no existe");
            }
            almacen.Estado = "Inactivo";
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
