using System.ComponentModel.DataAnnotations;

namespace inmobApi.DTOs
{
    public class UsuarioLogDto
    {
        [Required]
        public string Usuario { get; set; }
        [Required]
        public string Clave{ get; set;  }



    }
}