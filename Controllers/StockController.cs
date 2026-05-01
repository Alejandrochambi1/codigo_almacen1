using Almacen_MIS.Data;
using Almacen_MIS.Dominio;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Almacen_MIS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly Almacen_MISContext _context;

        public StockController(Almacen_MISContext context)
        {
            _context = context;
        }

        [HttpGet("lista")]
        public async Task<IActionResult> Get()
        {
            return Ok(await _context.Stock.ToListAsync());
        }

        [HttpGet("query")]
        public async Task<IActionResult> Query()
        {
            var data = await (
                from s in _context.Stock
                join p in _context.Producto on s.Id_Producto equals p.id_Producto
                join a in _context.Almacen on s.Id_Almacen equals a.id_Almacen
                select new
                {
                    Producto = p.Nombre,
                    Almacen = a.Nombre,
                    s.Cantidad
                }
            ).ToListAsync();

            return Ok(data);
        }

        [HttpGet("buscar/{codigoProducto}/{codigoAlmacen}")]
        public async Task<IActionResult> Buscar(string codigoProducto, string codigoAlmacen)
        {
            var data = await (
                from s in _context.Stock
                join p in _context.Producto on s.Id_Producto equals p.id_Producto
                join a in _context.Almacen on s.Id_Almacen equals a.id_Almacen
                where p.Codigo == codigoProducto && a.Codigo == codigoAlmacen
                select s
            ).FirstOrDefaultAsync();

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        [HttpPost("crear")]
        public async Task<IActionResult> Post(string codigoProducto, string codigoAlmacen, int cantidad)
        {
            var producto = await (
                from p in _context.Producto
                where p.Codigo == codigoProducto && p.Estado != "Inactivo"
                select p
            ).FirstOrDefaultAsync();

            var almacen = await (
                from a in _context.Almacen
                where a.Codigo == codigoAlmacen && a.Estado != "Inactivo"
                select a
            ).FirstOrDefaultAsync();

            if (producto == null || almacen == null)
                return BadRequest("No existe");

            var existe = await (
                from s in _context.Stock
                where s.Id_Producto == producto.id_Producto && s.Id_Almacen == almacen.id_Almacen
                select s
            ).FirstOrDefaultAsync();

            if (existe != null)
                return BadRequest("Ya existe el stock");

            var stock = new Stock
            {
                Id_Producto = producto.id_Producto,
                Id_Almacen = almacen.id_Almacen,
                Cantidad = cantidad
            };

            _context.Stock.Add(stock);
            await _context.SaveChangesAsync();

            return Ok("Creado");
        }

        [HttpPut("actualizar/{codigoProducto}/{codigoAlmacen}/{cantidad}")]
        public async Task<IActionResult> Put(string codigoProducto, string codigoAlmacen, int cantidad)
        {
            var stock = await (
                from s in _context.Stock
                join p in _context.Producto on s.Id_Producto equals p.id_Producto
                join a in _context.Almacen on s.Id_Almacen equals a.id_Almacen
                where p.Codigo == codigoProducto && a.Codigo == codigoAlmacen
                select s
            ).FirstOrDefaultAsync();

            if (stock == null)
                return NotFound();

            stock.Cantidad = cantidad;
            await _context.SaveChangesAsync();

            return Ok("Actualizado");
        }

        [HttpDelete("borrar/{codigoProducto}/{codigoAlmacen}")]
        public async Task<IActionResult> Delete(string codigoProducto, string codigoAlmacen)
        {
            var stock = await (
                from s in _context.Stock
                join p in _context.Producto on s.Id_Producto equals p.id_Producto
                join a in _context.Almacen on s.Id_Almacen equals a.id_Almacen
                where p.Codigo == codigoProducto && a.Codigo == codigoAlmacen
                select s
            ).FirstOrDefaultAsync();

            if (stock == null)
                return NotFound();

            _context.Stock.Remove(stock);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}