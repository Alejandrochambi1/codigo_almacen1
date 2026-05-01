using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Almacen_MIS.Dominio
{
    public class Producto_Almacen
    {
        [Key]
        public int Id { get; set; }
        public int Id_Producto { get; set; }
        public int Id_Almacen { get; set; }
        public string Estado { get; set; } = "Activo";

        [ForeignKey("id_Producto")]
        [JsonIgnore]
        public Producto Producto { get; set; }
        
        [ForeignKey("id_Almacen")]
        [JsonIgnore]
        public Almacen Almacen { get; set; }
    }
}
