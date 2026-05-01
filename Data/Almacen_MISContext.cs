using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Almacen_MIS.Dominio;

namespace Almacen_MIS.Data
{
    public class Almacen_MISContext : DbContext
    {
        public Almacen_MISContext (DbContextOptions<Almacen_MISContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Producto { get; set; } = default!;
        public DbSet<Almacen> Almacen { get; set; } = default!;
        public DbSet<Producto_Almacen> Producto_Almacen { get; set; } = default!;
        public DbSet<Proveedor> Proveedor { get; set; } = default!;
        public DbSet<Producto_Proveedor> Producto_Proveedor { get; set; } = default!;
        public DbSet<Stock> Stock { get; set; } = default!;
        public DbSet<Producto_Proveedor_Almacen> Producto_Proveedor_Almacen { get; set; } = default!;
    }
}
