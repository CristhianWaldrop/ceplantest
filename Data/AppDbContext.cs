using CeplanTest.Models;
using Microsoft.EntityFrameworkCore;

namespace CeplanTest.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios => Set<Usuario>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Usuario de prueba para validar el login.
            // Usuario: jmendoza | Password: "Prueba123!" (hasheado con PBKDF2, ver PasswordHelper.cs)
            modelBuilder.Entity<Usuario>().HasData(new Usuario
            {
                Id = 1,
                TipoDocumento = "DNI",
                NombreUsuario = "jmendoza",
                PasswordHash = "100000.q83jFV5m6z0m0Zt8xVbF+A==.O8o7VJrfmUdGY9gb3ZI03xVLd/ee73LkH+wAVb3bO3M=",
                NombreCompleto = "Mendoza Quispe, July Camila",
                Cargo = "Administrador de Recursos",
                Dependencia = "011 Ministerio de Salud",
                Activo = true,
                Nombres = "July Camila",
                PrimerApellido = "Mendoza",
                SegundoApellido = "Quispe",
                NumeroDocumento = "07079879",
                FechaNacimiento = new DateTime(1994, 4, 15),
                Nacionalidad = "Peruana",
                Sexo = "Femenino",
                EstadoValidacionPIDE = "Validado",
                CorreoPrincipal = "test@minsa.gob.pe",
                TelefonoMovil = "+51 999 999 999",
                TipoContratacion = "CAS",
                FechaContratacion = new DateTime(2015, 3, 9)
            });
        }
    }
}
