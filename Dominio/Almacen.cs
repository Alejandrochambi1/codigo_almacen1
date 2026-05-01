using System.ComponentModel.DataAnnotations;

namespace Almacen_MIS.Dominio
{
    public class Almacen
    {
        [Key]
        public int id_Almacen { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public List<Producto_Almacen> Producto_Almacenes { get; set; }
        public string Estado { get; set; } = "Activo";
    }
}
