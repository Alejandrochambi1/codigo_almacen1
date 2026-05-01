using Almacen_MIS.Data;
using Almacen_MIS.Dominio;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Almacen_MIS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Producto_Proveedor_AlmacenController : ControllerBase
    {
        private readonly Almacen_MISContext _context;

        public Producto_Proveedor_AlmacenController(Almacen_MISContext context)
        {
            _context = context;
        }

        [HttpGet("lista")]
        public async Task<IActionResult> Get()
        {
            return Ok(await _context.Producto_Proveedor_Almacen.ToListAsync());
        }

        [HttpGet("query")]
        public async Task<IActionResult> Query()
        {
            var data = await (
                from ppa in _context.Producto_Proveedor_Almacen
                join p in _context.Producto on ppa.Id_Producto equals p.id_Producto
                join pr in _context.Proveedor on ppa.Id_Proveedor equals pr.id_Proveedor
                join a in _context.Almacen on ppa.Id_Almacen equals a.id_Almacen
                select new
                {
                    Producto = p.Nombre,
                    Proveedor = pr.Nombre,
                    Almacen = a.Nombre
                }
            ).ToListAsync();

            return Ok(data);
        }

        [HttpPost("crear")]
        public async Task<IActionResult> Post(string codigoProducto, string codigoProveedor, string codigoAlmacen)
        {
            var producto = await (
                from p in _context.Producto
                where p.Codigo == codigoProducto && p.Estado != "Inactivo"
                select p
            ).FirstOrDefaultAsync();

            var proveedor = await (
                from pr in _context.Proveedor
                where pr.Codigo == codigoProveedor && pr.Estado != "Inactivo"
                select pr
            ).FirstOrDefaultAsync();

            var almacen = await (
                from a in _context.Almacen
                where a.Codigo == codigoAlmacen && a.Estado != "Inactivo"
                select a
            ).FirstOrDefaultAsync();

            if (producto == null || proveedor == null || almacen == null)
                return BadRequest("No existe");

            var existe = await (
                from ppa in _context.Producto_Proveedor_Almacen
                where ppa.Id_Producto == producto.id_Producto &&
                      ppa.Id_Proveedor == proveedor.id_Proveedor &&
                      ppa.Id_Almacen == almacen.id_Almacen
                select ppa
            ).AnyAsync();

            if (existe)
                return BadRequest("Ya existe");

            var nuevo = new Producto_Proveedor_Almacen
            {
                Id_Producto = producto.id_Producto,
                Id_Proveedor = proveedor.id_Proveedor,
                Id_Almacen = almacen.id_Almacen
            };

            _context.Producto_Proveedor_Almacen.Add(nuevo);
            await _context.SaveChangesAsync();

            return Ok("Creado");
        }

        [HttpDelete("borrar/{codigoProducto}/{codigoProveedor}/{codigoAlmacen}")]
        public async Task<IActionResult> Delete(string codigoProducto, string codigoProveedor, string codigoAlmacen)
        {
            var data = await (
                from ppa in _context.Producto_Proveedor_Almacen
                join p in _context.Producto on ppa.Id_Producto equals p.id_Producto
                join pr in _context.Proveedor on ppa.Id_Proveedor equals pr.id_Proveedor
                join a in _context.Almacen on ppa.Id_Almacen equals a.id_Almacen
                where p.Codigo == codigoProducto &&
                      pr.Codigo == codigoProveedor &&
                      a.Codigo == codigoAlmacen
                select ppa
            ).FirstOrDefaultAsync();

            if (data == null)
                return NotFound();

            _context.Producto_Proveedor_Almacen.Remove(data);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}