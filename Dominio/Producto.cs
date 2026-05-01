using System.ComponentModel.DataAnnotations;

namespace Almacen_MIS.Dominio
{
    public class Producto
    {
        [Key]
        public int id_Producto { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public string Estado { get; set; } = "Activo";
        public List<Producto_Almacen> Producto_Almacenes { get; set; }
    }
}
