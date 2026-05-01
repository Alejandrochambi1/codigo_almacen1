using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Almacen_MIS.Dominio
{
    public class Producto_Proveedor_Almacen
    {
        [Key]
        public int Id { get; set; }

        public int Id_Producto { get; set; }
        public int Id_Proveedor { get; set; }
        public int Id_Almacen { get; set; }

        public string Estado { get; set; } = "Activo";

        [ForeignKey("Id_Producto")]
        [JsonIgnore]
        public Producto Producto { get; set; }

        [ForeignKey("Id_Proveedor")]
        [JsonIgnore]
        public Proveedor Proveedor { get; set; }

        [ForeignKey("Id_Almacen")]
        [JsonIgnore]
        public Almacen Almacen { get; set; }
    }
}
