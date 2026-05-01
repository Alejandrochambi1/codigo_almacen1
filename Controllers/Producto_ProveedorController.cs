using Almacen_MIS.Data;
using Almacen_MIS.Dominio;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Almacen_MIS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Producto_ProveedorController : ControllerBase
    {
        private readonly Almacen_MISContext _context;

        public Producto_ProveedorController(Almacen_MISContext context)
        {
            _context = context;
        }

        [HttpGet("query")]
        public async Task<IActionResult> Query()
        {
            var data = await (
                from pp in _context.Producto_Proveedor
                join p in _context.Producto on pp.Id_Producto equals p.id_Producto
                join pr in _context.Proveedor on pp.Id_Proveedor equals pr.id_Proveedor
                select new
                {
                    Producto = p.Nombre,
                    Proveedor = pr.Nombre
                }
            ).ToListAsync();

            return Ok(data);
        }

        [HttpPost("crear")]
        public async Task<IActionResult> Post(string codigoProducto, string codigoProveedor)
        {
            var producto = await (
                from p in _context.Producto
                where p.Codigo == codigoProducto
                select p
            ).FirstOrDefaultAsync();

            var proveedor = await (
                from pr in _context.Proveedor
                where pr.Codigo == codigoProveedor
                select pr
            ).FirstOrDefaultAsync();

            if (producto == null || proveedor == null)
                return BadRequest("No existe");

            var existe = await (
                from pp in _context.Producto_Proveedor
                where pp.Id_Producto == producto.id_Producto && pp.Id_Proveedor == proveedor.id_Proveedor
                select pp
            ).AnyAsync();

            if (existe)
                return BadRequest("Ya existe");

            _context.Producto_Proveedor.Add(new Producto_Proveedor
            {
                Id_Producto = producto.id_Producto,
                Id_Proveedor = proveedor.id_Proveedor
            });

            await _context.SaveChangesAsync();

            return Ok("Creado");
        }
    }
}
