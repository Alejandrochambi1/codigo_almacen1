using System.ComponentModel.DataAnnotations;

namespace Almacen_MIS.Dominio
{
    public class Proveedor
    {
        [Key]
        public int id_Proveedor { get; set; }

        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public string Estado { get; set; } = "Activo";

        public List<Producto_Proveedor> Producto_Proveedores { get; set; }
    }
}
