using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace inmobApi.Modelo
{
	public class Inquilino
	{
		[Key]
        [Display(Name = "Código")]
        
        [Column("id_inquilino")]
		public int IdInquilino { get; set; }
		[Required]
		[Column("nombre")]
		public string Nombre { get; set; }
		[Required]
		[Column("apellido")]
		public string Apellido { get; set; }
		[Required]
		[Column("dni")]
		public string Dni { get; set; }
		[Column("telefono")]
		public string Telefono { get; set; }
		[Required, EmailAddress]
		[Column("email")]
		public string Email { get; set; }
	}
}