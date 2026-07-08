using System.ComponentModel.DataAnnotations;

namespace CeplanTest.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un tipo de documento")]
        public string TipoDocumento { get; set; } = "DNI";

        [Required(ErrorMessage = "El usuario es obligatorio")]
        [Display(Name = "Usuario")]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;
    }
}
