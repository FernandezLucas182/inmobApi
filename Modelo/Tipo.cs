using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace inmobApi.Modelo{
    public class Tipo
    {   [Key]
        [Column("id_tipo")]
        public int IdTipo { get; set; }
        [Column("nombre")]
        public string? Nombre { get; set; } ="";
    }
}