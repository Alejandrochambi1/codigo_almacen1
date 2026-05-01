using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Almacen_MIS.Dominio
{
    public class Stock
    {
        [Key]
        public int Id { get; set; }

        public int Id_Producto { get; set; }
        public int Id_Almacen { get; set; }

        public int Cantidad { get; set; } = 0;

        [ForeignKey("Id_Producto")]
        [JsonIgnore]
        public Producto Producto { get; set; }

        [ForeignKey("Id_Almacen")]
        [JsonIgnore]
        public Almacen Almacen { get; set; }
    }
}
