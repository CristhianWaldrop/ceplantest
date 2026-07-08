using System.ComponentModel.DataAnnotations;

namespace CeplanTest.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string TipoDocumento { get; set; } = "DNI"; // DNI o CE

        [Required]
        [MaxLength(50)]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string NombreCompleto { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Cargo { get; set; }

        [MaxLength(150)]
        public string? Dependencia { get; set; }

        public bool Activo { get; set; } = true;

        // ---------- Bloqueo por intentos fallidos (CVF) ----------
        public int IntentosFallidos { get; set; } = 0;

        public DateTime? BloqueadoHasta { get; set; }

        // ---------- Datos del perfil ----------
        [MaxLength(100)]
        public string? Nombres { get; set; }

        [MaxLength(100)]
        public string? PrimerApellido { get; set; }

        [MaxLength(100)]
        public string? SegundoApellido { get; set; }

        [MaxLength(20)]
        public string? NumeroDocumento { get; set; }

        public DateTime? FechaNacimiento { get; set; }

        [MaxLength(50)]
        public string? Nacionalidad { get; set; }

        [MaxLength(20)]
        public string? Sexo { get; set; }

        [MaxLength(50)]
        public string? EstadoValidacionPIDE { get; set; }

        [MaxLength(150)]
        public string? CorreoPrincipal { get; set; }

        [MaxLength(150)]
        public string? CorreoSecundario { get; set; }

        [MaxLength(30)]
        public string? TelefonoMovil { get; set; }

        [MaxLength(30)]
        public string? TelefonoSecundario { get; set; }

        [MaxLength(50)]
        public string? TipoContratacion { get; set; }

        public DateTime? FechaContratacion { get; set; }
    }
}
