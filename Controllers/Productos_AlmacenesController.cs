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
    public class Productos_AlmacenesController : ControllerBase
    {
        private readonly Almacen_MISContext _context;

        public Productos_AlmacenesController(Almacen_MISContext context)
        {
            _context = context;
        }

        [HttpGet("Lista")]
        public async Task<IActionResult> GetProducto_Almacen()
        {
            return Ok(await _context.Producto_Almacen.ToListAsync());
        }
        [HttpGet("ListaReal")]
        public async Task<IActionResult> GetProducto_AlmacenReal()
        {
            return Ok(await (from pa in _context.Producto_Almacen
                             where pa.Estado != "Inactivo"
                             select pa).ToListAsync());
        }
        [HttpGet("Query")]
        public async Task<IActionResult> Query()
        {
            var query = await (from a in _context.Almacen
                               join pa in _context.Producto_Almacen on a.id_Almacen equals pa.Id_Almacen
                               join p in _context.Producto on pa.Id_Producto equals p.id_Producto
                               select new
                               {
                                   Almacen = a.Nombre,
                                   Producto = p.Nombre
                               }).ToListAsync(
                               );
            return Ok(query);
        }
        [HttpGet("QueryNavegacion")]
        public async Task<IActionResult> QueryNavegacion()
        {
            var query = (from a in _context.Almacen
                         from pa in _context.Producto_Almacen
                         from p in _context.Producto
                         where a.id_Almacen == pa.Id_Almacen && p.id_Producto == pa.Id_Producto
                         select new 
                         {
                             Almacen = a.Nombre,
                             Producto = p.Nombre
                         });
            return Ok(query);
        }

        [HttpGet("buscar/{codigoAlmacen}/{codigoProducto}")]
        public async Task<ActionResult<Producto_Almacen>> GetProducto_Almacen(string codigoAlmacen, string codigoProducto)
        {
            var producto_Almacen = await (from pa in _context.Producto_Almacen
                                          join p in _context.Producto on pa.Id_Producto equals p.id_Producto
                                          join a in _context.Almacen on pa.Id_Almacen equals a.id_Almacen
                                          where p.Codigo == codigoProducto && a.Codigo == codigoAlmacen && pa.Estado != "Inactivo"
                                          select pa).FirstOrDefaultAsync();

            if (producto_Almacen == null)
            {
                return NotFound("No existe");
            }

            return Ok(producto_Almacen);
        }

        [HttpPost("crear")]
        public async Task<IActionResult> PostProducto_Almacen(string codigoAlmacen, string codigoProducto)
        {
            Almacen? almacen = await (from a in _context.Almacen
                                     where a.Codigo == codigoAlmacen && a.Estado != "Inactivo"
                                     select a).FirstOrDefaultAsync();
            Producto? producto = await (from p in _context.Producto
                                       where p.Codigo == codigoProducto && p.Estado != "Inactivo"
                                        select p).FirstOrDefaultAsync();
            if (producto == null || almacen == null)
            {
                return BadRequest("Producto o Almacen no encontrado");
            }

            Producto_Almacen productoAlmacenExiste = await (from pae in _context.Producto_Almacen
                                                            where pae.Id_Producto == producto.id_Producto && pae.Id_Almacen == almacen.id_Almacen
                                                            select pae).FirstOrDefaultAsync();
            if (productoAlmacenExiste != null)
            {
                return BadRequest("El producto ya existe en el almacén");
            }

            Producto_Almacen pa = new Producto_Almacen()
            {
                Id_Almacen = almacen.id_Almacen,
                Id_Producto = producto.id_Producto,
                Almacen = almacen,
                Producto = producto
            };
            _context.Producto_Almacen.Add(pa);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProducto_Almacen", new { mensaje = "Se creo correctamente" });
        }

        [HttpDelete("borrar/{codigoAlmacen}/{codigoProducto}")]
        public async Task<IActionResult> DeleteProducto_Almacen(string codigoAlmacen, string codigoProducto)
        {
            var producto_Almacen = await (
                from pa in _context.Producto_Almacen
                join a in _context.Almacen on pa.Id_Almacen equals a.id_Almacen
                join p in _context.Producto on pa.Id_Producto equals p.id_Producto
                where a.Codigo == codigoAlmacen && p.Codigo == codigoProducto
                select pa
            ).FirstOrDefaultAsync();

            if (producto_Almacen == null)
            {
                return NotFound();
            }

            _context.Producto_Almacen.Remove(producto_Almacen);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
